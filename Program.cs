using System.Drawing;
using MyFrac = (long nom, long denom);
namespace LR4_K1S2_B1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			MyFrac f1 = (14, 88);
			MyFrac f2 = (-7, 6);

			Console.WriteLine("Перший дріб");
			Console.WriteLine(MyFracToString(f1));

			Console.WriteLine("Перший дріб, але кастрований");
			Console.WriteLine(MyFracToString(Normalize(f1)));

			Console.WriteLine("Другий дріб");
			Console.WriteLine(MyFracToString(f2));

			Console.WriteLine("Також другий але з виділеною цілою частиною");
			Console.WriteLine(ToStringWithIntPart((-7, 6)));

			Console.WriteLine("Сума дробів");
			Console.WriteLine(MyFracToString(Normalize(Plus(f1, f2))));

			Console.WriteLine("Різниця");
			Console.WriteLine(MyFracToString(Normalize(Minus(f1, f2))));

			Console.WriteLine("Добуток");
			Console.WriteLine(MyFracToString(Normalize(Multiply(f1, f2))));

			Console.WriteLine("Частка");
			Console.WriteLine(MyFracToString(Normalize(Divide(f1, f2))));

			Console.WriteLine("Десятковий вигляд");
			Console.WriteLine(DoubleValue(f1));
			Console.WriteLine(DoubleValue(f2));

			Console.WriteLine("CalcExpr1\nВиберіть n");
			Console.WriteLine(MyFracToString(CalcExpr1(int.Parse(Console.ReadLine()))));

			Console.WriteLine("CalcExpr2\nВиберіть n");
			Console.WriteLine(MyFracToString(CalcExpr2(int.Parse(Console.ReadLine()))));
		}

		static string MyFracToString(MyFrac f)
		{
			return $"{f.nom}/{f.denom}";
		}

		static MyFrac Normalize(MyFrac f)
		{
			long gcd = NSD(Math.Abs(f.nom), Math.Abs(f.denom));
			long nom = f.nom / gcd;
			long denom = f.denom / gcd;
			if (denom < 0)
			{
				nom = -nom;
				denom = -denom;
			}
			return (nom, denom);
		}

		static long NSD(long a, long b)
		{
			while (b != 0)
			{
				(a, b) = (b, a % b);
			}
			return a;
		}
		static string ToStringWithIntPart(MyFrac f)
		{
			f = Normalize(f);
			string result = $"({Math.Abs(f.nom) / f.denom} + {Math.Abs(f.nom) % f.denom}/{f.denom})";
			if (f.nom < 0)
			{
				result = "-" + result;
			}
			return result;
		}
		static double DoubleValue(MyFrac f)
		{
			return (double)f.nom / f.denom;
		}
		static MyFrac Plus(MyFrac f1, MyFrac f2)
		{
			MyFrac result =
			(
				f1.nom * f2.denom + f1.denom * f2.nom,
				f1.denom * f2.denom
			);//Воно заставило мене написати цю єрись😭😭😭
			return Normalize(result);
		}
		static MyFrac Minus(MyFrac f1, MyFrac f2)
		{
			MyFrac result =
			(
				f1.nom * f2.denom - f1.denom * f2.nom,
				f1.denom * f2.denom
			);
			return Normalize(result);
		}
		static MyFrac Multiply(MyFrac f1, MyFrac f2)
		{
			MyFrac result =
			(
				f1.nom * f2.nom,
				f1.denom * f2.denom
			);
			return Normalize(result);
		}
		static MyFrac Divide(MyFrac f1, MyFrac f2)
		{
			MyFrac result =
			(
				f1.nom * f2.denom,
				f1.denom * f2.nom
			);
			return Normalize(result);
		}
		static MyFrac CalcExpr1(int n)
		{
			MyFrac sum = (0, 1);
			for (int i = 1; i <= n; i++)
			{
				MyFrac t = (1, i * (i + 1));
				sum = Plus(sum, t);
			}
			return Normalize(sum);
		}
		static MyFrac CalcExpr2(int n)
		{
			MyFrac ans = (1, 1);
			for (int i = 2; i <= n; i++)
			{
				MyFrac term = (i * i - 1, i * i);
				ans = Multiply(ans, term);
			}
			return Normalize(ans);
		}
	}
}