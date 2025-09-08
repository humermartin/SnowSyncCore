using System;

namespace SnowSyncCoreRepository.Models
{
    public class IncomingProcessModel
    {
        public string JsonMessage { get; set; }

        public string ClassName { get; set; }

        public string ProcessingMessage { get; set; }

        public int Status { get; set; }

        public string Customer { get; set; }

        public DateTime? Created { get; set; }

    }
}
