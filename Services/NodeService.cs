using Microsoft.EntityFrameworkCore;
using TreePetProjekt.Data;
using TreePetProjekt.Models;

namespace TreePetProjekt.Services
{
    
    public class NodeService
    {
        private readonly DataContext _dataContext;
        private const string cycleError = "Нельзя создать циклическую ссылку";

        public NodeService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<List<Node>> GetNodesListAsync()
        {
            return await _dataContext.Nodes
                .Include(x => x.Children)
                .ToListAsync();
        }

        public async Task<Node?> GetNodeIdAsync(int id)
        {
            return _dataContext.Nodes
                .Include(x => x.Children)
                .FirstOrDefault(x => x.Id == id);
        }

        public async Task<Node> CreateNodeAsync(Node node)
        {
            await using var transaction = await _dataContext.Database.BeginTransactionAsync();
            try
            {
                if (node.ParentId != null) {
                    if (await CreatesCycleAsync(node.ParentId.Value, node.Id))
                        throw new InvalidOperationException();
                }
            
                _dataContext.Nodes.Add(node);
                await _dataContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return node;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

        }

        private async Task<bool> CreatesCycleAsync(int parentId, int nodeId)
        {
            if (parentId == nodeId) return true;
            var parent = await _dataContext.Nodes.FindAsync(parentId);
            while (parent?.ParentId != null)
            {
                if (parent.ParentId == nodeId) return true;
                parent = await _dataContext.Nodes.FindAsync(parent.ParentId);
            }
            return false;
        }

        public async Task<Node> UpdateNodeAsync(Node node)
        {
            await using var transaction = await _dataContext.Database.BeginTransactionAsync();
            try
            {
                if (node.ParentId != null && await CreatesCycleAsync(node.ParentId.Value, node.Id))
                    throw new InvalidOperationException(cycleError);

                _dataContext.Nodes.Update(node);
                await _dataContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return node;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteNodeAsync(Node node)
        {
            await using var transaction = await _dataContext.Database.BeginTransactionAsync();
            try
            {
                await DeleteNodeRecursive(node);
                await _dataContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        async Task DeleteNodeRecursive(Node node)
        {
            await _dataContext.Entry(node).Collection(n => n.Children).LoadAsync();

            foreach (var n in node.Children)
            {
                await DeleteNodeRecursive(n);
            }
            _dataContext.Nodes.Remove(node);
        }
    }
}
