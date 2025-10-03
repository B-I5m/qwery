using System;


   void PrintOrderStatus(OrderStatus status)
    {
    switch (status)
    {
        case OrderStatus.Pending:
            Console.WriteLine("Order is pending.");
            break;
        case OrderStatus.Processing:
            Console.WriteLine("Order is in processing.");
            break;
        case OrderStatus.Shipped:
            Console.WriteLine("Order has been shipped.");
            break;
        case OrderStatus.Delivered:
            Console.WriteLine("Order has been delivered.");
            break;
                
        }
    }

   
        PrintOrderStatus(OrderStatus.Pending);
        PrintOrderStatus(OrderStatus.Processing);
        PrintOrderStatus(OrderStatus.Shipped);
        PrintOrderStatus(OrderStatus.Delivered);

