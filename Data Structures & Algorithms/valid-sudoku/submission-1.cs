public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var hs = new HashSet<char>();

        // Check rows
        for (int row = 0; row < 9; row++) {
            for (int i = 0; i < 9; i++) {
                if (board[row][i] == '.') {
                    continue;
                }
                if (hs.Contains(board[row][i])) {
                    return false;
                }
                hs.Add(board[row][i]);
            }
            hs.Clear();
        }

        // Check columns
        for (int col = 0; col < 9; col++) {
            for (int i = 0; i < 9; i++) {
                if (board[i][col] == '.') {
                    continue;
                }
                if (hs.Contains(board[i][col])) {
                    return false;
                }
                hs.Add(board[i][col]);
            }
            hs.Clear();
        }

        // Check sub-boxes by each center
        for (int square = 0; square < 9; square++) {
            for (int i = 0; i < 3; i++) {
                for (int j = 0; j < 3; j++) {
                    int row = (square / 3) * 3 + i;
                    int col = (square % 3) * 3 + j;
                    if (board[row][col] == '.') {
                        continue;
                    }
                    if (hs.Contains(board[row][col])) {
                        return false;
                    }
                    hs.Add(board[row][col]);
                }
            }
            hs.Clear();
        }
        return true;
    }
}
