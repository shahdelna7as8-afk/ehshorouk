
#region Q1
//double R = 3;
//double pi = 3.141592653;
//double area = pi * R * R;
//Console.WriteLine(area.ToString("F9"));
#endregion
#region Q2
//int x = 5;
//int y = 10;
//int X = int.Parse(Console.ReadLine());
//int Y= int.Parse(Console.ReadLine());
//Console.WriteLine(X + " + " + Y + " = " + (X + Y));
//Console.WriteLine(X + " * " + Y + " = " + (X * Y));
//Console.WriteLine(X + " - " + Y + " = " + (X - Y));
#endregion
#region Q3
//Console.Write("enter A: ");
//int A = int.Parse(Console.ReadLine());
//Console.Write("enter B: ");
//int B = int.Parse(Console.ReadLine());
//if (A % B ==0|| B % A==0)
//{
//    Console.WriteLine("Multiples");
//}
//else
//{
//    Console.WriteLine("No Multiples");
//}
#endregion
#region Q4
//Console.Write("enter A:");
//int A =int .Parse(Console.ReadLine());
//Console.Write("enter B:");
//int B = int.Parse(Console.ReadLine());
//Console.Write("enter C:");
//int C = int.Parse(Console.ReadLine());
//int Max = A;
//int Min = A;
//if (B < Min) Min = B; else if (C < Min) Min = C;
//if (B>Max) Max = B; else if (C>Max) Max = C;
//Console.WriteLine(Min + " " + Max);
#endregion
#region Q5
//char x = char.Parse(Console.ReadLine());
//if (x >= 0 && x <= 9)
//{
//    Console.WriteLine("is digit");
//}
//else
//{
//    Console.WriteLine("alpha");
//    if (x >= 'A' && x <= 'Z')
//    {
//        Console.WriteLine("is capital");
//    }
//    else if (x >= 'a' && x <= 'z')
//    {
//        Console.WriteLine("is small");
//    }
//}
#endregion
#region Q6
//string input = Console.ReadLine();
//char[] arr = input.ToCharArray();
//int A = arr[0] - '0';
//char S = arr[2];
//int B = arr[4] - '0';
//int C = 0;
//for (int i = 8; i < arr.Length; i++)
//{
//    C = C * 10 + (arr[i] - '0');
//}
//int result = 0;
//if (S == '+') result = A + B;
//else if (S == '-') result = A - B;
//else if (S == '*') result = A * B;
//if (result == C)
//    Console.WriteLine("Yes");
//else
//    Console.WriteLine(result);
#endregion
#region Q7
//        string input = Console.ReadLine();
//        char[] arr = input.ToCharArray();

//        int[] nums = new int[4];
//        int index = 0;   
//        int count = 0;    

//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (arr[i] != ' ')
//            {
//                index = index * 10 + (arr[i] - '0');
//            }
//            else
//            {
//                nums[count] = index;
//                count++;
//                index = 0;
//            }
//        }
//nums[count] = index;
//        int result = 1;
//for (int i = 0; i < 4; i++)
//{
//    result = (result * nums[i]) % 100;
//}
//        Console.WriteLine(result.ToString("D2"));
#endregion
#region Q8
//string s = Console.ReadLine();
//char[] a = s.ToCharArray();
//int A = a[0] - '0';
//int B = a[1] - '0';
//int C = a[2] - '0';
//int D = a[3] - '0';
//double left = Math.Pow(A, B);
//double right = Math.Pow(C, D);
//Console.WriteLine(left > right ? "Yes" : "No");
#endregion
#region Q9
//int n = int.Parse(Console.ReadLine());
//Console.WriteLine(n);
#endregion
#region Q10
//string s = Console.ReadLine();
//int x = 0;
//for (int i = 0; i < s.Length; i++)
//{
//    if (s[i] >= '0' && s[i] <= '9')
//    { }
//    x = x * 10 + (s[i] - '0');
//}
#endregion
#region Q11
//string s = Console.ReadLine();
//int start = int.Parse(Console.ReadLine());
//int length = int.Parse(Console.ReadLine());

//string sub = "";
//for (int i = start; i < start + length; i++)
//    sub += s[i];
//Console.WriteLine(sub);
#endregion
#region Q12
//string a = Console.ReadLine();
//string b = Console.ReadLine();
//Console.WriteLine(a + b);
#endregion
#region Q13
//double p = double.Parse(Console.ReadLine());
//double r = double.Parse(Console.ReadLine());
//double t = double.Parse(Console.ReadLine());
//double I = (p * r * t) / 100;
//Console.WriteLine(I);
#endregion
#region Q15
//int n = int.Parse(Console.ReadLine());

//if (n % 3 == 0 && n % 4 == 0)
//{
//    Console.WriteLine("Yes");
//}
//else
//{
//    Console.WriteLine("No");
//}

#endregion
#region Q16
//int n = int.Parse(Console.ReadLine());

//if (n % 2 == 0)
//{
//    Console.WriteLine("Even");
//}
//else
//{
//    Console.WriteLine("Odd");
//}
#endregion
#region Q17
//char c = Console.ReadLine()[0];

//if (c == 'a' || c == 'A')
//{
//    Console.WriteLine("vowel");
//}
//else if (c == 'e' || c == 'E')
//{
//    Console.WriteLine("vowel");
//}
//else if (c == 'i' || c == 'I')
//{
//    Console.WriteLine("vowel");
//}
//else if (c == 'o' || c == 'O')
//{
//    Console.WriteLine("vowel");
//}
//else if (c == 'u' || c == 'U')
//{
//    Console.WriteLine("vowel");
//}
//else
//{
//    Console.WriteLine("consonant");
//}
#endregion