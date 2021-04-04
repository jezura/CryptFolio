
namespace ReactAPI.Models
{
    public class CryptoWithFavorite : Crypto
    {
        public bool IsFavorite { get; }

        public CryptoWithFavorite(Crypto crypto, bool isFavorite)
        {
            this.Id = crypto.Id;
            this.Image = crypto.Image;
            this.Name = crypto.Name;
            this.Symbol = crypto.Symbol;
            this.CurrentPrice = crypto.CurrentPrice;
            this.LastUpdated = crypto.LastUpdated;
            this.MarketCapRank = crypto.MarketCapRank;
            this.PriceChange24H = crypto.PriceChange24H;
            this.PriceChangePercentage24H = crypto.PriceChangePercentage24H;
            this.Ath = crypto.Ath;
            this.IsFavorite = isFavorite;
        }
    }
}