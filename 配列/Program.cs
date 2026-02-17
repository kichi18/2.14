// See https://aka.ms/new-console-template for more information

//課題①

using System.Linq;
using System.Linq.Expressions;

//配列を宣言
string[] a = new　[] { "aaa", "bbb", "ccc", "ddd", "abc" };

if (a.Contains("aaa"))
{
    //配列に"aaa"が含まれている場合の処理
    Console.WriteLine("含んでいます");
}
else
{
    //配列に"aaa"が含まれていない場合の処理
    Console.WriteLine("含んでいません");
}

//課題②

List<string> bird = new List<string>();

bird.Add("crow");
bird.Add("sparrow");
bird.Add("swallow");
bird.Add("pigeon");

bird.Remove("sparrow");

bird.RemoveAt(1);

foreach (string b in bird)
{
    Console.WriteLine(b);
}
