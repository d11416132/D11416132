// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
// 變數宣告與初始化
int a = 10;
int b = 20;
int sum = a + b;
double pi = 3.14159;
float f = 1.23f;
decimal money = 100.50m;
string name = "資管系";
char grade = 'A';
bool isPassed = true;
long population = 23000000;
short temp = -5;
byte age = 21;
uint score = 95;
ulong bigNumber = 1234567890123456789;
sbyte small = -10;
ushort utemp = 100;

// 變數運算
int x = 5;
int y = 3;
int z = x * y;
double area = pi * x * x;
float height = 175.5f;
float weight = 70.2f;
float bmi = weight / ((height / 100) * (height / 100));

// 字串操作
string hello = "Hello";
string world = "World";
string message = hello + ", " + world + "!";
string upper = message.ToUpper();
string lower = message.ToLower();
int length = message.Length;

// 布林運算
bool isAdult = age >= 18;
bool isSenior = age >= 65;
bool canVote = isAdult && !isSenior;

// 變數重新賦值
a = 15;
b = 25;
sum = a + b;

// 顯示結果
Console.WriteLine("姓名: " + name);
Console.WriteLine("年齡: " + age);
Console.WriteLine("分數: " + score);
Console.WriteLine("通過: " + isPassed);
Console.WriteLine("人口: " + population);
Console.WriteLine("溫度: " + temp);
Console.WriteLine("金額: " + money);
Console.WriteLine("成績: " + grade);
Console.WriteLine("BMI: " + bmi);
Console.WriteLine("訊息: " + message);
Console.WriteLine("訊息長度: " + length);
Console.WriteLine("大寫: " + upper);
Console.WriteLine("小寫: " + lower);
Console.WriteLine("可以投票: " + canVote);
Console.WriteLine("圓面積: " + area);
Console.WriteLine("大數字: " + bigNumber);
Console.WriteLine("小數字: " + small);
Console.WriteLine("無符號溫度: " + utemp);
