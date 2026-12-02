using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class LINQ {
    public static void Main(String[] args) {
        int[] scores = {97, 98, 81, 60};

        IEnumerable<int> sQ = from score in scores where score>80 select score;

        //executes the query
        foreach(var i in sQ) Console.Write(i + " ");
    }
}
