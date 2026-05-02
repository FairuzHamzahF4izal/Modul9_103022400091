using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

    public class TransferDetails
    {
        public int threshold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
    }

    public class Confirmation
    {
        public string en { get; set; }
        public string id { get; set; }
    }

    public class BankTransferConfig
    {
        public string lang { get; set; }
        public TransferDetails transfer { get; set; }
        public List<string> methods { get; set; }
        public Confirmation confirmation { get; set; }

        public BankTransferConfig()
        {
            lang = "id";
            transfer = new TransferDetails
            {
                threshold = 25000000,
                low_fee = 6500,
                high_fee = 15000
            };
            methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
            confirmation = new Confirmation
            {
                en = "yes",
                id = "ya"
            };
        }
    }

    public class ConfigProcessor
    {
        private const string FilePath = "bank_transfer_config.json";

        public static BankTransferConfig ReadConfig()
        {
        
        {
                string jsonString = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<BankTransferConfig>(jsonString);
            }

    }
    }
