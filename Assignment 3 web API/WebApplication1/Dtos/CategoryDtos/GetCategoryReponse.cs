namespace WebApplication1.Dtos.CategoryDtos
{
    /// <summary>
    /// Category details returned by the category lookup endpoint.
    /// </summary>
    public class GetCategoryReponse
    {
        /// <summary>
        /// Gets the category's unique identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the category's name.
        /// </summary>
        public string Name { get; set; }
    }
}
