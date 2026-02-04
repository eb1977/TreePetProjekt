using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreePetProjekt.DTos;
using TreePetProjekt.Models;
using TreePetProjekt.Services;

namespace TreePetProjekt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NodesController : ControllerBase
    {
        private readonly NodeService _service;

        public NodesController(NodeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<NodeDto>>> GetTree()
        {
            var nodes = await _service.GetNodesListAsync();
            return nodes.Select(n => MapNode(n)).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NodeDto>> GetNodea(int id)
        {
            var node = await _service.GetNodeIdAsync(id);
            if (node == null) return NotFound();
            return MapNode(node);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<NodeDto>> CreateNode(Node node)
        {
            var created = await _service.CreateNodeAsync(node);
            return MapNode(created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<NodeDto>> UpdateNode(int id, Node node)
        {
            if (id != node.Id) return BadRequest();
            var updated = await _service.UpdateNodeAsync(node);
            return MapNode(updated);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNode(int id)
        {
            var node = await _service.GetNodeIdAsync(id);
            if (node == null) return NotFound();
            await _service.DeleteNodeAsync(node);
            return NoContent();
        }

        [HttpGet("export")]
        public async Task<ActionResult<List<NodeDto>>> Export()
        {
            var tree = await _service.GetNodesListAsync();
            return Ok(tree.Select(MapNode).ToList());
        }

        private static NodeDto MapNode(Node node) => new()
        {
            Id = node.Id,
            Name = node.Name,
            Children = node.Children.Select(c => MapNode(c)).ToList()
        };
    }
}
