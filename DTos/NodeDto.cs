namespace TreePetProjekt.DTos
{
    public class NodeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<NodeDto> Children { get; set; } = new();
    }
}
