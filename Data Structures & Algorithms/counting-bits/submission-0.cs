public class Solution {
    public int[] CountBits(int n) {
        int[] weird = new int[n+1];
        for (int i = 0; i <= n; i++) {
            weird[i] = bitsOf(i);
        }
        return weird;
    }

    private int bitsOf(int n) {
        var count = 0;
        while (n != 0) {
            n &= n - 1;
            count++;
        }
        return count;
    }
}
