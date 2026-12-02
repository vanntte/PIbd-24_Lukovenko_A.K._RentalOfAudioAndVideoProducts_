using RentalOfAudioandVideoProducts.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Repositories
{
    public interface ISellerRepository
    {
        IEnumerable<Seller> ReadSellers();
        Seller ReadSellerById(int id);
        void CreateSeller(Seller seller);
        void UpdateSeller(Seller seller);
        void DeleteSeller(int id);
    }
}
