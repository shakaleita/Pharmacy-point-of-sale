namespace DS9.Domain;
public sealed record Product(string Sku,decimal Price,int Stock);
public sealed record SaleLine(string Sku,int Quantity);
public sealed class Checkout {
 private readonly Dictionary<string,Product> inventory=new(StringComparer.OrdinalIgnoreCase);
 public void Add(Product p){ArgumentException.ThrowIfNullOrWhiteSpace(p.Sku);if(p.Stock<0||p.Price<0||decimal.Round(p.Price,2)!=p.Price)throw new ArgumentException("Invalid product");inventory.Add(p.Sku,p);}
 public int Stock(string sku)=>inventory[sku].Stock;
 public decimal Sell(IEnumerable<SaleLine> lines){
  var items=lines.ToArray();if(items.Length==0||items.Any(x=>x.Quantity<=0||string.IsNullOrWhiteSpace(x.Sku)))throw new ArgumentException("Invalid sale");
  var order=items.GroupBy(x=>x.Sku,StringComparer.OrdinalIgnoreCase).ToDictionary(g=>g.Key,g=>g.Sum(x=>x.Quantity),StringComparer.OrdinalIgnoreCase);
  decimal total=0;
  foreach(var (sku,qty) in order){if(!inventory.TryGetValue(sku,out var p)||p.Stock<qty)throw new InvalidOperationException("Unavailable item");total=checked(total+p.Price*qty);}
  foreach(var (sku,qty) in order)inventory[sku]=inventory[sku] with { Stock=inventory[sku].Stock-qty };
  return total;
 }
}
