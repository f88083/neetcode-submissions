public class Solution {
    public bool IsValidSudoku(char[][] board) {
        HashSet<char> seen = new HashSet<char>();

        // Rows
        for (int row = 0; row < 9; row++) {
            for (int i = 0; i < 9; i++) {
                if (board[row][i] == '.') continue;
                if (seen.Contains(board[row][i])) {
                    return false;
                }
                seen.Add(board[row][i]);
            }
            seen.Clear();
        }

        // Columns
        for (int col = 0; col < 9; col++) {
            for (int i = 0; i < 9; i++) {
                if (board[i][col] == '.') continue;
                if (seen.Contains(board[i][col])) {
                    return false;
                }
                seen.Add(board[i][col]);
            }
            seen.Clear();
        }

        // Each sub box
        for (int box = 0; box < 9; box++) {
            for (int row = 0; row < 3; row++) {
                for (int col = 0; col < 3; col++) {
                    int nowRow = (box / 3) * 3 + row;
                    int nowCol = (box % 3) * 3 + col;
                    if (board[nowRow][nowCol] == '.') continue;
                    if (seen.Contains(board[nowRow][nowCol])) {
                        return false;
                    }
                    seen.Add(board[nowRow][nowCol]);
                }
            }
            seen.Clear();
        }

        return true;
    }
}
