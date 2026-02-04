namespace TreePetProjekt.Models
{
    public class Node
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public Node? Parent { get; set;}
        public ICollection<Node> Children { get; set; } = new List<Node>();
    }
}
