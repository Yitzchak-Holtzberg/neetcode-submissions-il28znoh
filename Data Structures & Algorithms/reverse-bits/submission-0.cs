public class Solution {
    public uint ReverseBits(uint n) {
        var result = 0u;
        var count = 0;  
        while(count < 32){
            var bit = n & 1;
            result = result <<1; 
            result |= bit;
            n = n>>1;
            count++;
        }
        return result;
    }
}
