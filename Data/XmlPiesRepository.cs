using Domain;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Data
{
    public class XmlPiesRepository : IPiesRepository
    {

        private readonly string _filePath;
        private readonly XmlSerializer _serializer;

        public XmlPiesRepository()
        {
            _filePath = StorageHelper.GetFilePath("psy.xml");
            _serializer = new XmlSerializer(typeof(List<Pies>));
        }

        // Odczyt
        private List<Pies> LoadData()
        {
            if (!File.Exists(_filePath))
                return new List<Pies>();

            using (var stream = new FileStream(_filePath, FileMode.Open))
            {
                return (List<Pies>)_serializer.Deserialize(stream);
            }
        }

        // Zapis
        private void SaveData(List<Pies> data)
        {
            using (var stream = new FileStream(_filePath, FileMode.Create))
            {
                _serializer.Serialize(stream, data);
            }
        }

        public Task<IEnumerable<Pies>> GetAll()
        {
            var data = LoadData();
            return Task.FromResult(data.AsEnumerable());
        }

        public Task<Pies?> GetByID(int id)
        {
            var data = LoadData();
            var pies = data.FirstOrDefault(p => p.PiesID == id);
            return Task.FromResult(pies);
        }

        public Task Add(Pies pies)
        {
            var data = LoadData();

            // Auto ID
            pies.PiesID = data.Any() ? data.Max(p => p.PiesID) + 1 : 1;

            data.Add(pies);
            SaveData(data);

            return Task.CompletedTask;
        }

        public Task Update(Pies pies)
        {
            var data = LoadData();

            var existing = data.FirstOrDefault(p => p.PiesID == pies.PiesID);
            if (existing != null)
            {
                existing.Imie = pies.Imie;
                existing.Waga = pies.Waga;

                SaveData(data);
            }

            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var data = LoadData();

            var pies = data.FirstOrDefault(p => p.PiesID == id);
            if (pies != null)
            {
                data.Remove(pies);
                SaveData(data);
            }

            return Task.CompletedTask;
        }
    }
}
