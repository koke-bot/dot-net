using System; 


namespace practical.Unit1
{
    
       public delegate void AddToCartOpeartion(string ItemName, string ItemPrice);

       public class MultiCastDelegate
    {
        
         public void AddToCart(string ItemName, string ItemPrice)
        {
            Console.WriteLine($"Item Name: {ItemName} and Item Price: {ItemPrice} is added to cart");
            
        }

        public void GenerateInvoice(string ItemName, string ItemPrice)
        {
            Console.WriteLine($"Item Name: {ItemName} and Item Price: {ItemPrice} is added to invoice");
        }   

        public static void Main()
        {
            
               MultiCastDelegate multiCastDelegate = new MultiCastDelegate();
               AddToCartOpeartion addToCartOpeartion = multiCastDelegate.AddToCart;
               addToCartOpeartion += multiCastDelegate.GenerateInvoice;
               addToCartOpeartion.Invoke("Mobile", "10000");

        }

    }

}