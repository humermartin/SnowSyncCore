namespace TamAccess.Model
{
    public class TamColumn
    {
        /// <summary>
        /// Gets or sets the column name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the column datatype
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// Gets or sets the column maxlength
        /// </summary>
        public int? MaxLength { get; set; }
    }
}
