using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1. Tính toán cơ bản
        Console.Write("Nhập số 1, phép tính, số 2: ");
        double a = double.Parse(Console.ReadLine());
        char o = Console.ReadKey().KeyChar;
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine($"\nKQ: {(o == '+' ? a + b : o == '-' ? a - b : o == '*' ? a * b : a / b)}");

        // 2. Tính giá trị hàm số
        for (int y = -5; y <= 5; y++)
            Console.WriteLine($"y={y} => x={y * y + 2 * y + 1}");

        // 3. Tính vận tốc
        Console.Write("Nhập mét, giờ, phút, giây: ");
        float m = float.Parse(Console.ReadLine()), h = float.Parse(Console.ReadLine()), p = float.Parse(Console.ReadLine()), s = float.Parse(Console.ReadLine());
        float t = h + p / 60 + s / 3600;
        Console.WriteLine($"{(m / 1000) / t} km/h | {((m / 1000) / t) / 1.609f} mph");

        // 4. Hình cầu
        Console.Write("Nhập r: ");
        double r = double.Parse(Console.ReadLine());
        Console.WriteLine($"S={4 * Math.PI * r * r} | V={4.0 / 3 * Math.PI * Math.Pow(r, 3)}");

        // 5. Kiểm tra ký tự
        Console.Write("Nhập ký tự: ");
        char c = Console.ReadKey().KeyChar;
        Console.WriteLine("\nLoại: " + ("aeiou".Contains(char.ToLower(c)) ? "Nguyên âm" : char.IsDigit(c) ? "Số" : "Khác"));
    }

}

class Baitap
{
    static void Main1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 1. Kiểm tra loại tam giác
        Console.Write("Nhập 3 cạnh tam giác: ");
        int a = int.Parse(Console.ReadLine()), b = int.Parse(Console.ReadLine()), c = int.Parse(Console.ReadLine());
        if (a == b && b == c) Console.WriteLine("Tam giác đều");
        else if (a == b || b == c || a == c) Console.WriteLine("Tam giác cân");
        else Console.WriteLine("Tam giác thường");

        // 2. Tổng và trung bình 10 số
        int tong10 = 0;
        Console.WriteLine("Nhập 10 số:");
        for (int i = 0; i < 10; i++) tong10 += int.Parse(Console.ReadLine());
        Console.WriteLine($"Tổng: {tong10}, Trung bình: {tong10 / 10.0}");

        // 3. Bảng cửu chương
        Console.Write("Nhập số cửu chương: ");
        int n3 = int.Parse(Console.ReadLine());
        for (int i = 1; i <= 10; i++) Console.WriteLine($"{n3} x {i} = {n3 * i}");

        // 4 & 5. Vẽ hình tam giác số (Dùng mẫu 1)
        Console.Write("Nhập số hàng: ");
        int hang = int.Parse(Console.ReadLine());
        for (int i = 1; i <= hang; i++)
        {
            for (int j = 1; j <= i; j++) Console.Write(j);
            Console.WriteLine();
        }

        // 6. Chuỗi Harmonic
        Console.Write("Nhập n cho chuỗi Harmonic: ");
        int n6 = int.Parse(Console.ReadLine());
        double tongH = 0;
        for (int i = 1; i <= n6; i++)
        {
            Console.Write($"1/{i} " + (i < n6 ? "+ " : ""));
            tongH += 1.0 / i;
        }
        Console.WriteLine($"\nTổng: {tongH}");

        // 7. Số hoàn hảo trong khoảng
        Console.Write("Nhập khoảng tìm số hoàn hảo: ");
        int max7 = int.Parse(Console.ReadLine());
        for (int i = 1; i <= max7; i++)
        {
            int tam = 0;
            for (int j = 1; j < i; j++) if (i % j == 0) tam += j;
            if (tam == i) Console.Write(i + " ");
        }

        // 8. Số nguyên tố
        Console.Write("\nNhập số kiểm tra nguyên tố: ");
        int n8 = int.Parse(Console.ReadLine()), dem = 0;
        for (int i = 1; i <= n8; i++) if (n8 % i == 0) dem++;
        Console.WriteLine(dem == 2 ? "Là số nguyên tố" : "Không phải số nguyên tố");
    }
}
