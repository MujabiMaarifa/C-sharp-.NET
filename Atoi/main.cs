using System;

public class Atoi {
    public static void Main(string[] args) {
        string s = "the numbers are 1097";
//        string e = "1337c0d3";
        int result = myAtoi(s);
        Console.WriteLine(result);
    }
    public static int myAtoi(string s) {
        int n=s.Length, i=0, sign=1;
        long number=0, digit=0, limit, max=int.MaxValue, min=int.MinValue;

        //skip any empty spaces
        while(i<n && s[i]==' ') i++;

        //signedness -- determine the sign
        while(i<n && s[i]=='-') {sign=-1; i++;}
        while(i<n && s[i]=='+') i++; 

        //Set limits
        limit =sign==1 ? max : min;
        while(i<n) {
            if(s[i]<'0' || s[i]>'9') break;
            digit=s[i]-'0';
            if(number>(limit-digit)/10) return sign==1 ? (int)max : (int)min;
            number = number * 10 + digit;
            i++;
        }
        return (int) number*sign;
    }
}
