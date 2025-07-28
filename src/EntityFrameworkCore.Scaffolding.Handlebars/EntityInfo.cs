using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Scaffolding.Handlebars
{
    /// <summary>
    /// Entity info.
    /// </summary>
    public class EntityInfo
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public EntityInfo() { }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="name">Name type.</param>
        /// <param name="schema">Schema name.</param>
        public EntityInfo(string name, string schema)
        {
            Name = name;
            Schema = schema;
        }

        /// <summary>
        /// Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Schema
        /// </summary>
        public string Schema { get; set; }
    }
}
