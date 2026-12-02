using System.Text;

string word = Console.ReadLine();
int n = int.Parse(Console.ReadLine());
string result = "";
for(int i=0; i<n; i++)
{
    result += word+" - ";
}
Console.WriteLine(result);
Console.WriteLine("-----------------------------------------------------------------");
StringBuilder text = new StringBuilder();
for(int i = 0; i<=n; i++)
{
    if(i>0)
       text.Append(word + " - ");
}
Console.WriteLine(text.ToString());