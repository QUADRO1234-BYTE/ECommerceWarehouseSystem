using System;
using System.IO;
using System.Text;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.Services;

namespace ECommerceWarehouseSystem.Utilities
{
    public static class FileManager
    {
        private static readonly string dataDirectory =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ECommerceWarehouseSystem",
                "Data");

        private static readonly string dataFile =
            Path.Combine(dataDirectory, "warehouse_data.txt");

        public static void InitializeStorage()
        {
            Directory.CreateDirectory(dataDirectory);
        }

        public static string GetStorageLocation()
        {
            return dataFile;
        }

        public static bool HasSavedData()
        {
            return File.Exists(dataFile);
        }

        public static string[] LoadData()
        {
            InitializeStorage();

            if (!File.Exists(dataFile))
            {
                return Array.Empty<string>();
            }

            return File.ReadAllLines(dataFile, Encoding.UTF8);
        }

        // Replaces the saved file using a temporary file.
        public static void SaveData(string[] records)
        {
            InitializeStorage();

            string temporaryFile = dataFile + ".tmp";

            File.WriteAllLines(
                temporaryFile,
                records,
                Encoding.UTF8);

            File.Move(temporaryFile, dataFile, true);
        }

        // Records a successfully completed system operation.
        public static void RecordAction(params string[] fields)
        {
            string[] encodedFields = new string[fields.Length];

            for (int i = 0; i < fields.Length; i++)
            {
                encodedFields[i] =
                    Uri.EscapeDataString(fields[i]);
            }

            string record = string.Join("|", encodedFields);

            string[] records = LoadData();

            Array.Resize(ref records, records.Length + 1);

            records[records.Length - 1] = record;

            SaveData(records);
        }

        // Restores records and operational sequences.
        public static int RestoreData(
            ProductManager productManager,
            OrderManager orderManager,
            WarehouseManager warehouseManager)
        {
            string[] records = LoadData();

            int restoredCount = 0;

            for (int i = 0; i < records.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(records[i]))
                {
                    continue;
                }

                string[] fields = records[i].Split('|');

                for (int j = 0; j < fields.Length; j++)
                {
                    fields[j] =
                        Uri.UnescapeDataString(fields[j]);
                }

                bool restored = false;

                switch (fields[0])
                {
                    case "PRODUCT" when fields.Length == 3:

                        restored = productManager.RegisterProduct(
                            fields[1], fields[2]);

                        break;

                    case "ORDER" when fields.Length == 7:

                        if (int.TryParse(
                                fields[5], out int quantity) &&
                            Enum.TryParse<OrderPriority>(
                                fields[6], out OrderPriority priority))
                        {
                            restored = orderManager.RegisterOrder(
                                fields[1],
                                fields[2],
                                fields[3],
                                fields[4],
                                quantity,
                                priority);
                        }

                        break;

                    case "PROCESS_STANDARD"
                        when fields.Length == 2:

                        restored =
                            orderManager.ProcessStandardOrder(
                                out Order standardOrder)
                            && standardOrder.OrderID == fields[1];

                        break;

                    case "PROCESS_PRIORITY"
                        when fields.Length == 2:

                        restored =
                            orderManager.ProcessPriorityOrder(
                                out Order priorityOrder)
                            && priorityOrder.OrderID == fields[1];

                        break;

                    case "LOAD_PACKAGE"
                        when fields.Length == 2:

                        restored = warehouseManager.LoadPackage(
                            fields[1], out _);

                        break;

                    case "DISPATCH_PACKAGE"
                        when fields.Length == 2:

                        restored =
                            warehouseManager.DispatchPackage(
                                out Package package)
                            && package.OrderID == fields[1];

                        break;
                }

                if (!restored)
                {
                    throw new InvalidDataException(
                        $"Unable to restore saved record " +
                        $"at line {i + 1}.");
                }

                restoredCount++;
            }

            return restoredCount;
        }
    }
}