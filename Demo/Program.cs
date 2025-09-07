


using Day_01_G03 ;
using System.Net.Http.Headers;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region  Implictly type local variable [var , dynamic ] 

            #region var 


            ////  string Data = "Ahmed"; 


            //var Data = "Ahmed"; // implictly type 
            //                    // compiler will detect datatype of variable at compilation time 
            //                    // based on initial value 


            ////   var x = null; // invalid 


            //Data = null;
            //Data = "Mostafa";
            // Data = 10;  // invalid 











            #endregion


            #region dynamic  


            // dynamic Data = "Ali";    // clr will detect datatype of variable at runtime time 
            //                          // based on last value 


            // dynamic x;


            // dynamic y = null;



            // Data = 10;
            // Data = true; 


            //// foreach (var x in Data ) 












            #endregion




            #endregion



            #region Extenstion method

            //int x = 12345;

            //// int y = Intextention.Reverse(x);

            //// Console.WriteLine(y);


            //int y = x.Reverse();
            //Console.WriteLine(y);





            #endregion





            #region ANOUNEMUS TYPE 


            //   Empolyee empolyee = new Empolyee { Id = 10, name = "ahmed", salary = 5000 }; 




            var emp3 = new { id = 10, name = "ahmed", salary = 5000 };
            Console.WriteLine(emp3);
            Console.WriteLine(emp3.GetType().Name);//<>f__AnonymousType0`3



            var emp4 = new { id = emp3.id, name = emp3.name, salary = 8000 };
            Console.WriteLine(emp4);
            Console.WriteLine(emp4.GetType().Name);// <> f__AnonymousType0`3


            var emp5 = emp3 with { salary = 10000 };
            Console.WriteLine(emp5);
            Console.WriteLine(emp5.GetType().Name);//<>f__AnonymousType0`3

            // the same type because they have same property and case sensetive and same order 



            var emo6 = new {  name = "ahmed", salary = 5000 };
            Console.WriteLine(emo6 );
            Console.WriteLine(emo6.GetType().Name);









            #endregion




            #region what is linq 

            //List<int> numbers = new List<int> { 1, 2, 3, 5, 6, 7, 8, 9, 10 };

            //List<int> oddnumbers = numbers.Where(num => num % 2 == 1).ToList(); 

            //foreach(int num in oddnumbers )
            //{
            //    Console.WriteLine(num);
            //}



            #endregion


            Console.Clear();

            #region linq syntax 

            //List<int> numbers = new List<int> { 1, 2, 3, 5, 6, 7, 8, 9, 10 };

            #region fluent syntax
            //1.Fluent Syntax
            // 1.1 Call "LINQ Operators" as Static Method
            // List<int> oddnumbers = Enumerable.Where(numbers, num => num % 2 == 1).ToList();


            //Call "LINQ Operators" As Extension Method[Recommended]


            //var oddnumbers = numbers.Where(num => num % 2 == 1); 
            //foreach ( var num in oddnumbers )
            //{
            //    Console.WriteLine(num);
            //}
            #endregion


            #region query syntax 

            //var query = from n in numbers
            //            where n % 2 == 1
            //            select n;
            //foreach (var item in query)
            //{
            //    Console.WriteLine(item);
            //}




            #endregion











            #endregion






            #region  LINQ  Execution Ways

            //Deferred Execution


            //List<int> numbers = new List<int> { 1, 2, 3, 5, 6, 7, 8, 9, 10 };

            // var queryy = numbers.Where(x => x % 2 == 1);


            //numbers.AddRange(new int[] { 11, 12, 13, 14, 15 }); 

            //foreach (var item in queryy)
            //{
            //    Console.WriteLine(item);
            //}


            //Immediate Execution


            //List<int> numbers = new List<int> { 1, 2, 3, 5, 6, 7, 8, 9, 10 };

            //var queryy = numbers.Where(x => x % 2 == 1) .ToList();


            //numbers.AddRange(new int[] { 11, 12, 13, 14, 15 });

            //foreach (var item in queryy)
            //{
            //    Console.WriteLine(item);
            //}







            #endregion





            #region datasetup



            
            Console.WriteLine(ListGenerator.ProductsList[0]);
            Console.WriteLine(ListGenerator.CustomersList[0]);









            #endregion






            #region Filtration [Restrication] Operators - Where 

            #region example 01 


            //var result = ListGenerator.ProductsList.Where(p => p.UnitsInStock == 0);

            //result = from p in ListGenerator.ProductsList
            //         where p.UnitsInStock == 0
            //         select p; 



            #endregion



            #region example02


            //var result = ListGenerator.ProductsList.Where(p => p.UnitsInStock > 0 && p.Category ==" Meat / Poultry");

            //result = from p in ListGenerator.ProductsList
            //         where p.UnitsInStock > 0 && p.Category == "Meat/Poultry"
            //         select p; 

            #endregion





            #region example03

            //var result = ListGenerator.ProductsList.Where((p, i) i => i < 10, p.unitinstock == 0) ) ; 



            #endregion

            #endregion






            #region Transformation [Projection] Operators [Select , Select Many]


            #region example01

            //Select Product Name



            //var result = ListGenerator.ProductsList.Select(p => p.ProductName);


            //result = from p in ListGenerator.ProductsList
            //         select p.ProductName;


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item );
            //}


            #endregion




            #region example02

            //var result = ListGenerator.CustomersList.Select(c => c.CustomerName);


            //result = from c in ListGenerator.CustomersList
            //         select c.CustomerName;


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}




            #endregion




            #region example03

            //var result = ListGenerator.CustomersList.SelectMany(c => c.Orders);


            //result = from c in ListGenerator.CustomersList
            //         from o in Order 
            //         //select o ; 




            #endregion




            #region example04


            //var result = ListGenerator.ProductsList.Select(p => new { p.ProductID, p.ProductName });

            //result = from p in ListGenerator.ProductsList 
            //         select new { p.ProductID, p.ProductName };





            #endregion




            #region example05


            //var result = ListGenerator.ProductsList.Where(p => p.UnitsInStock > 0).Select(p => new { p.ProductID, p.ProductName, p.UnitPrice, newprice = p.UnitPrice * 0.9m });




            //result = from p in ListGenerator.ProductsList
            //         where p.UnitsInStock > 0
            //         select (new
            //         {
            //             p.ProductID,
            //             p.ProductName,
            //             p.UnitPrice,
            //             newprice = p.UnitPrice * 0.9m
            //         });






            #endregion






            #endregion






            #region Ording Operators [Ascending , Descending , Reverse , ThenBy , ThenByDescending]






            //var result = ListGenerator.ProductsList.OrderBy(p => p.UnitPrice);


            //result = from p in ListGenerator.ProductsList
            //         orderby p.UnitPrice
            //         select p;




            //var result = ListGenerator.ProductsList.OrderDescending();


            //result = from p in ListGenerator.ProductsList
            //         orderby p.UnitPrice descending 
            //         select p;





            //var result = ListGenerator.ProductsList.OrderBy(p => p.UnitPrice).ThenBy(p => p.UnitsInStock);


            //var resultt = ListGenerator.ProductsList.OrderBy(p => p.UnitPrice).ThenBy(p => p.UnitsInStock).Reverse;













            #endregion









            #region Elements Operator - Immediate Execution [Valid Only With Fluent Syntax]

            Console.Clear();
            #region first and firstordefault
            //var result = ListGenerator.ProductsList.First();
            //Console.WriteLine(result);


            //var result = ListGenerator.ProductsList.First(p => p.UnitsInStock == 0);
            //  Console.WriteLine(result);


            //List<Product> numbers = new List<Product>();
            //var result = numbers.First();
            //Console.WriteLine(result);



            //List<Product> numbers = new List<Product>();
            //var result = numbers.FirstOrDefault();
            //Console.WriteLine(result);
            #endregion






            #region last and lastordefault
            //var result = ListGenerator.ProductsList.Last();
            //Console.WriteLine(result);


            //var result = ListGenerator.ProductsList.Last(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);


            //List<Product> numbers = new List<Product>();
            //var result = numbers.Last();
            //Console.WriteLine(result);



            //List<Product> numbers = new List<Product>();
            //var result = numbers.LastOrDefault();
            //Console.WriteLine(result);
            #endregion





            #region elementat 

            //var result = ListGenerator.ProductsList.ElementAt(10);
            //Console.WriteLine(result);


            //List<Product> numbers = new List<Product>();
            //var resultt = numbers.ElementAtOrDefault(0);
            //Console.WriteLine(result);


            #endregion






            #region single


            //var result = ListGenerator.ProductsList.Single();
            //Console.WriteLine(result);



            //var resulet = ListGenerator.ProductsList.SingleOrDefault();
            //Console.WriteLine(resulet);



            //List<Product> numbers = new List<Product>();
            //var resultt = numbers.Single();
            //Console.WriteLine(resultt);



            //List<Product> numbers = new List<Product>();
            //var resultt = numbers.SingleOrDefault();
            //Console.WriteLine(resultt);




            //var result = (from p in ListGenerator.ProductsList    // hyperd syntax is (query ). flauent 
            //              where p.UnitsInStock == 0
            //              select new
            //              {
            //                  p.ProductID,
            //                  p.ProductName
            //              }).FirstOrDefault(); 




            #endregion

            #endregion










            #region Aggregate Operators  - Immediate Execution


            //var result = ListGenerator.ProductsList.Max();
            //Console.WriteLine(result);


            //var result = ListGenerator.ProductsList.Max(p=>p.UnitPrice);
            //Console.WriteLine(result);


            //var result = ListGenerator.ProductsList.Sum(p => p.UnitPrice);
            //Console.WriteLine(result);


            //var result = ListGenerator.ProductsList.Average(p=>p.UnitsInStock);
            //Console.WriteLine(result);



            //string[] names = { "ali", "amr", "mona", "mohammed" };
            //var result =    names.Aggregate((str1, str2) => $"{str1} {str2} ");
            //Console.WriteLine(result);
            





            #endregion 





















        }
    }
}
