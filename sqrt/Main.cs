using System;
public class Sqrt{
    public static void Main() {
        int x = 81;
        int res = sqrt(x);
        Console.WriteLine($"The output is:{res} ");
    }

    public static int sqrt(int x) {
        int low=1, high=x/2, val=1;
        if(x<2) return x;
        while(low<=high) {
            int mid = low+(high-low)/2;
            long sq=(long)mid*mid;
            if(sq==x) return mid;
            if(sq<x) {
                val = mid;
                low = mid+1;
            } else{
                high=mid-1;
            }
        }
        return val;
    }
}
