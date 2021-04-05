import React, { Component } from 'react';

export class Prices extends Component {
  static displayName = Prices.name;

  constructor(props) {
    super(props);
    this.state = { prices: [], loading: true };
  }

  componentDidMount() {
    this.populatePricesData();
  }

  static renderPricesTable(prices) {
    return (
      <table className='table table-striped' aria-labelledby="tabelLabel">
        <thead>
          <tr>
            <th>Crypto type</th>
            <th>Price source</th>
            <th>Price SELL</th>
            <th>Price BUY</th>
          </tr>
        </thead>
        <tbody>
          {prices.map(prices =>
            <tr key={prices.currencyType}>
              <td>{prices.currencyType}</td>
              <td style={{color: "blue"}}>{prices.source}</td>
              <td style={{color: "green"}}>{prices.priceSell}</td>
              <td style={{color: "red"}}>{prices.priceBuy}</td>
            </tr>
          )}
        </tbody>
      </table>
    );
  }

  render() {
    let contents = this.state.loading
      ? <p><em>Loading...</em></p>
      : Prices.renderPricesTable(this.state.prices);

    return (
      <div>
        <h1 id="tabelLabel" >Crypto actual prices</h1>
        <p>Aktuální ceny vybraných kryptoměn</p>
        {contents}
      </div>
    );
  }

  async populatePricesData() {
    const response = await fetch('api/ActualPrice');
    const data = await response.json();
    this.setState({ prices: data, loading: false });
  }
}
