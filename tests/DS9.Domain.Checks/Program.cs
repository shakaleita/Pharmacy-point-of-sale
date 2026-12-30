using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var c=new Checkout();c.Add(new Product("SOAP",2.35m,5));c.Add(new Product("BANDAGE",1.10m,2));Reject(()=>c.Sell([new("SOAP",3),new("BANDAGE",3)]));Check(c.Stock("SOAP")==5);Check(c.Sell([new("SOAP",1),new("soap",2),new("BANDAGE",1)])==8.15m);Check(c.Stock("SOAP")==2);Reject(()=>c.Sell([new("SOAP",3)]));
Console.WriteLine($"PASS: {passed} domain assertions");
