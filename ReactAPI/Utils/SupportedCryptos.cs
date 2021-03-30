namespace ReactAPI.Utils
{
    public class SupportedCryptos
    {
        private static readonly string[] supportedCryptos = new string[100]
        {
        "bitcoin", "ethereum", "binancecoin", "tether", "cardano", "polkadot", "ripple", "uniswap", "theta-token", "litecoin",
        "chainlink", "usd-coin", "bitcoin-cash", "stellar", "wrapped-bitcoin", "filecoin", "terra-luna", "dogecoin", "vechain", "crypto-com-chain",
        "solana", "kusama", "cosmos", "tron", "aave", "monero", "eos", "iota", "bitcoin-cash-sv", "avalanche-2",
        "okb", "binance-usd", "tezos", "ftx-token", "nem", "algorand", "neo", "hedera-hashgraph", "dai", "chiliz",
        "compound-ether", "compound-usd-coin", "cdai", "havven", "elrond-erd-2", "pancakeswap-token", "huobi-token", "bittorrent-2", "enjincoin", "sushi",
        "decred", "dash", "the-graph", "zilliqa", "holotoken", "leo-token", "harmony", "near", "maker", "matic-network",
        "celsius-degree-token", "pundi-x", "ecomi", "compound-governance-token", "ravencoin", "basic-attention-token", "huobi-btc", "zcash", "terrausd", "bmax",
        "decentraland", "thorchain", "nexo", "ethereum-classic", "icon", "blockstack", "uma", "bancor", "ontology", "arweave",
        "siacoin", "ankr", "yearn-finance", "waves", "0x", "swissborg", "reserve-rights-token", "ethos", "flow", "fantom",
        "xsushi", "digibyte", "dent", "republic-protocol", "iostoken", "paxos-standard", "amp-token", "omisego", "qtum", "curve-dao-token"				
        };

        public static string[] GetSupportedCryptos()
        {
            return supportedCryptos;
        }
    }
}