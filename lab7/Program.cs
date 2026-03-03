
using ATM_Event_Demo;

namespace ATM_Event_Demo
{

    public delegate void NotifyHandler(string message);

    class Account
    {
 
        public event NotifyHandler OnTransaction;

        public string OwnerName { get; set; }
        public string PhoneNumber { get; set; }
        public double Balance { get; private set; }

        public Account(string ownerName, string phone, double balance)
        {
            OwnerName = ownerName;
            PhoneNumber = phone;
            Balance = balance;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Số tiền rút không hợp lệ!");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Không đủ số dư!");
                return;
            }

            Balance -= amount;

        
            OnTransaction?.Invoke(
                $"[SMS] Đã rút {amount} VND. Số dư còn lại: {Balance} VND"
            );
        }

    
        public void Transfer(Account receiver, double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Số tiền chuyển không hợp lệ!");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Không đủ số dư để chuyển!");
                return;
            }

            Balance -= amount;
            receiver.Balance += amount;

          
            OnTransaction?.Invoke(
                $"[SMS] Đã chuyển {amount} VND đến {receiver.OwnerName}. Số dư còn lại: {Balance} VND"
            );

        
            receiver.OnTransaction?.Invoke(
                $"[SMS] Bạn vừa nhận {amount} VND từ {OwnerName}. Số dư hiện tại: {receiver.Balance} VND"
            );
        }
    }


    class Phone
    {
        public void ReceiveNotification(string message)
        {
            Console.WriteLine(message);
        }
    }
}
class Program
{
    static void Main(string[] args)
    { Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Tạo 2 tài khoản
        Account acc1 = new Account("Phát", "0909123456", 1000000);
        Account acc2 = new Account("Nam", "0911123456", 500000);

        // Tạo điện thoại
        Phone phone1 = new Phone();
        Phone phone2 = new Phone();

        // Đăng ký sự kiện
        acc1.OnTransaction += phone1.ReceiveNotification;
        acc2.OnTransaction += phone2.ReceiveNotification;

        Console.WriteLine("=== RÚT TIỀN ===");
        acc1.Withdraw(200000);

        Console.WriteLine("\n=== CHUYỂN TIỀN ===");
        acc1.Transfer(acc2, 300000);

        Console.WriteLine("\n=== KẾT THÚC ===");
    }
}