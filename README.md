# Первый урок по C#

👩‍💻 Автор: Исозода Мохитобон  
📚 Группа: 11-507  

---

## 📌 Что мы делали на парах
- Учились запускать первые программы на C#
- Вывели на экран "Привет, мир"
- создавали README файл
- Решили задачи

---

## 📝 Пример кода

 public static void Task2(decimal price, bool premium)
    {
        int sk = 0;
        if (premium) {
            price *= 0.8m;
            sk += 20;
            //price = price * 0.8m;
        }
        else if (price>1000) {price*=0.9m; sk+= 10;}
        else {price*=0.95m; sk +=5;}
        Console.WriteLine("Финальная цена " + price + " скидка составила " + sk.ToString() + "%");
    }
## Пример кода 2 
namespace Lesson3;

class Program
{

    static void Main(string[] args)
    {
        
        Console.WriteLine(CalculateTriangleArea(10,20));
        
    }

    static double CalculateTriangleArea(double baseValue, double height)
    {
       double Area = (baseValue * height)/2;
       return Area; 
    }

    public static void GreetUser(string name)
    {
        Console.WriteLine("Привет, " + name);
    }

    public static void Task1(int a)
    {
        //int a = int.Parse(Console.ReadLine());
        bool isPositive = a>0;
        bool isEven = (a%2)==0;
        string positive = isPositive?"положительным":"отрицательным";
        string even = isEven?"четным":"нечетным";
        Console.WriteLine("Число " + a + " является " + positive + " и " + even);
        Console.WriteLine($"Число {a} является {positive} и {even}");
        Console.WriteLine("Число {0} является {1} и {2}", a, positive, even);
    }
    public static void Task2(decimal price, bool premium)
    {
        int sk = 0;
        if (premium) {
            price *= 0.8m;
            sk += 20;
            //price = price * 0.8m;
        }
        else if (price>1000) {price*=0.9m; sk+= 10;}
        else {price*=0.95m; sk +=5;}
        Console.WriteLine("Финальная цена " + price + " скидка составила " + sk.ToString() + "%");
    }
    public static void Task3(string numb)
    {
        if(int.TryParse(numb,out int numb1))
        {
            switch (numb1)
            {
                case 1:
                    Console.WriteLine("Сложение");
                    break; // Обязательный выход!
                case 2:
                    Console.WriteLine("Вычитание");
                    break;
                case 3:
                    Console.WriteLine("Умножение");
                    break;
                case 4:
                    Console.WriteLine("Деление");
                    break;
                default: // Выполняется, если ни один case не cовпал
                    Console.WriteLine("Неизвестная операция");
                    break;
            }
        }
    }
