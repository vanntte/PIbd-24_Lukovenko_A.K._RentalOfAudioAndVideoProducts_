using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories.Implementations
{
    internal class SellerRepository : ISellerRepository
    {
        public void CreateSeller(Seller seller) { }
        public void DeleteSeller(int id) { }
        public Seller ReadSellerById(int id) => Seller.CreateEntity(0, string.Empty);
        public IEnumerable<Seller> ReadSellers() => [];
        public void UpdateSeller(Seller seller) { }
    }
}
