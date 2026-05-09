// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("yXv428n0//DTf7F/DvT4+Pj8+fokswUqOTCm4bR00vn6XaObijZ693v49vnJe/jz+3v4+Plmf2T6T1/n6Z8XRSOkLqiIT+0FHV1xhHJpf5waZ6ysFIcKjiT+jXdYGX8NcobfVymJloNc0wUxsJr/kmdaiKHOqd8CM6KDOjtTpGLTBzr4fG566nNxGyUK3xxg3vLD39NyvPixi2lILuyDqzCCyYiRf/qllE7DVxlbYyEmuIh2yy9gmr18snR6/kPsZ0MduUva8MziCxHfuy8cKMn11P8pk2olQT/L6qMe2op4YHDYqlZx8iEE6z63wKtmyeNq98nLpp4utXd94yd8Q9qB9vnwQ25R2rnpW+FDkbz9P4XScbpMx1IWm4CRwKELdPv6+Pn4");
        private static int[] order = new int[] { 0,12,12,13,10,11,10,10,8,11,11,13,12,13,14 };
        private static int key = 249;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
