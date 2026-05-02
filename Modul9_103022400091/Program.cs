using System;

namespace BankTransfer
{
    class Program
    {
        static void Main(string[] args)
        {
            BankTransferConfig config = ConfigProcessor.ReadConfig();

            if (config.lang == "en")
                Console.Write("Please insert the amount of money to transfer: ");
            else
                Console.Write("Masukkan jumlah uang yang akan di-transfer: ");

            int inputAmount = int.Parse(Console.ReadLine());

            int transferFee = (inputAmount <= config.transfer.threshold) ?
                               config.transfer.low_fee : config.transfer.high_fee;
            int totalAmount = inputAmount + transferFee;

            if (config.lang == "en")
            {
                Console.WriteLine($"Transfer fee = {transferFee}");
                Console.WriteLine($"Total amount = {totalAmount}");
            }
            else
            {
                Console.WriteLine($"Biaya transfer = {transferFee}");
                Console.WriteLine($"Total biaya = {totalAmount}");
            }

            if (config.lang == "en")
                Console.WriteLine("Select transfer method:");
            else
                Console.WriteLine("Pilih metode transfer:");

            for (int i = 0; i < config.methods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {config.methods[i]}");
            }

            Console.Write("Choose: ");
            int methodChoice = int.Parse(Console.ReadLine());
            string selectedMethod = config.methods[methodChoice - 1];

            string confirmationToken = (config.lang == "en") ? config.confirmation.en : config.confirmation.id;

            if (config.lang == "en")
                Console.Write($"Please type \"{confirmationToken}\" to confirm the transaction: ");
            else
                Console.Write($"Ketik \"{confirmationToken}\" untuk mengkonfirmasi transaksi: ");

            string inputConfirm = Console.ReadLine();

            if (inputConfirm == confirmationToken)
            {
                if (config.lang == "en")
                    Console.WriteLine($"The transfer is completed using {selectedMethod}");
                else
                    Console.WriteLine($"Proses transfer berhasil menggunakan {selectedMethod}");
            }
            else
            {
                if (config.lang == "en")
                    Console.WriteLine("Transfer is cancelled");
                else
                    Console.WriteLine("Transfer dibatalkan");
            }
        }
    }
}