using System;
using System.Collections.Generic;
using System.Text;

namespace SnowSyncCoreRepository.NotificationHelper
{
    public class NotificationByType
    {
        /// <summary>
        /// Gets or sets the missing location value
        /// </summary>
        public bool MissingLocation { get; set; }

        /// <summary>
        /// Gets or sets the missing user value
        /// </summary>
        public bool MissingUser { get; set; }

        /// <summary>
        /// Gets or sets the missing inventar user
        /// </summary>
        public bool MissingInventarUser { get; set; }

        /// <summary>
        /// Gets or sets the missing costcenter value
        /// </summary>
        public bool MissingCostCenter { get; set; }

        /// <summary>
        /// Gets or sets the missing hardware value
        /// </summary>
        public bool MissingHardware { get; set; }

        /// <summary>
        /// Gets or sets the missing software value
        /// </summary>
        public bool MissingSoftware { get; set; }

        /// <summary>
        /// Gets or sets the missing product type value
        /// </summary>
        public bool MissingProductType { get; set; }

        /// <summary>
        /// Gets or sets the missing stockroom value
        /// </summary>
        public bool MissingStockRom { get; set; }

    }
}
