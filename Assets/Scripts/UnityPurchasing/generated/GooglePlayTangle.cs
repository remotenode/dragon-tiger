// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("oyAuIRGjICsjoyAgIYNAkJVquq4Bk+/j0FSu9lrxRcgy7Rg1vHMfboRx2fE5BHsgE1g6UQ7F4XsRo24nEaMgAxEsJygLp2mn1iwgICAkISIuI7YazCyanVdL96CUGOzEOYPd0bozcQB/3bxJen8a6SDwmPZEw5kAkD9Oi7pHVX2n2/nmG1eXs7WCbvS8QMRwlSab+sNEpOBvW7TN6FIx+j37LGGGbrf/bsZeY8tfTjLtrazri/iE8bwwvGEdtdcMe/tPMyJCjsz2GPLtbBEr0oGTnKt3hOwdAP5nD0Q/zYBsLD4nxAEAs7LuJKlG7gJUapsLr8LaruB0HMacsdkR4+pmbA+FOPcAa/Nufi853le92EXIt2H10Y44abaMhjRBcCMiICEg");
        private static int[] order = new int[] { 1,10,2,10,4,9,12,12,11,11,13,12,13,13,14 };
        private static int key = 33;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
