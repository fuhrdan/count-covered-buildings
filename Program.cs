//*****************************************************************************
//** 3531. Count Covered Buildings                                  leetcode **
//*****************************************************************************
//** A city of buildings in rows and lines,                                  **
//** Some stand alone while one aligns.                                      **
//** With neighbors on each side, above, and below                           **
//** The covered one stands where the four winds blow.                       **
//*****************************************************************************


typedef struct {
    int a; // first key (x for row-sort, y for col-sort)
    int b; // second key (y for row-sort, x for col-sort)
} Pair;

int cmpRow(const void *p1, const void *p2) {
    const Pair *A = p1;
    const Pair *B = p2;
    if (A->a != B->a) return (A->a < B->a) ? -1 : 1;
    if (A->b != B->b) return (A->b < B->b) ? -1 : 1;
    return 0;
}

int cmpCol(const void *p1, const void *p2) {
    const Pair *A = p1;
    const Pair *B = p2;
    if (A->a != B->a) return (A->a < B->a) ? -1 : 1; // a is y here
    if (A->b != B->b) return (A->b < B->b) ? -1 : 1; // b is x here
    return 0;
}

// lower_bound for key 'val' on field .a in array arr of length n
int lower_bound_a(Pair *arr, int n, int val) {
    int l = 0, r = n; // returns first index i with arr[i].a >= val (or n)
    while (l < r) {
        int mid = l + (r - l) / 2;
        if (arr[mid].a < val) l = mid + 1; else r = mid;
    }
    return l;
}

// upper_bound for key 'val' on field .a in array arr of length n
int upper_bound_a(Pair *arr, int n, int val) {
    int l = 0, r = n; // returns first index i with arr[i].a > val (or n)
    while (l < r) {
        int mid = l + (r - l) / 2;
        if (arr[mid].a <= val) l = mid + 1; else r = mid;
    }
    return l;
}

// lower_bound on field .b inside arr[l..r-1], returns first idx with arr[idx].b >= val (or r)
int lower_bound_b_range(Pair *arr, int l, int r, int val) {
    int lo = l, hi = r;
    while (lo < hi) {
        int mid = lo + (hi - lo) / 2;
        if (arr[mid].b < val) lo = mid + 1; else hi = mid;
    }
    return lo;
}

int countCoveredBuildings(int n, int** buildings, int buildingsSize, int* buildingsColSize) {
    int m = buildingsSize;
    if (m == 0) return 0;

    // Prepare arrays for sorting:
    Pair *rowArr = (Pair*)malloc(sizeof(Pair) * m); // sorted by (x, y) -> a=x, b=y
    Pair *colArr = (Pair*)malloc(sizeof(Pair) * m); // sorted by (y, x) -> a=y, b=x
    if (!rowArr || !colArr) {
        // allocation fail (very unlikely for constraints), return 0
        return 0;
    }

    for (int i = 0; i < m; ++i) {
        int x = buildings[i][0];
        int y = buildings[i][1];
        rowArr[i].a = x; rowArr[i].b = y;
        colArr[i].a = y; colArr[i].b = x;
    }

    qsort(rowArr, m, sizeof(Pair), cmpRow);
    qsort(colArr, m, sizeof(Pair), cmpCol);

    int covered = 0;

    for (int i = 0; i < m; ++i) {
        int x = buildings[i][0];
        int y = buildings[i][1];

        // Row check (same x): find range in rowArr where a == x
        int rowL = lower_bound_a(rowArr, m, x);
        int rowR = upper_bound_a(rowArr, m, x);
        if (rowR - rowL < 3) {
            // If fewer than 3 buildings in the row, cannot have both left and right
            goto col_check;
        }
        // inside rowArr[rowL..rowR-1], search for this y
        int posY = lower_bound_b_range(rowArr, rowL, rowR, y);
        if (!(posY < rowR && rowArr[posY].b == y)) {
            // should not happen if inputs unique and consistent, but treat as not covered
            goto col_check;
        }
        // check existence of smaller y and larger y in same row:
        if (!(posY > rowL && posY + 1 < rowR)) {
            // no left or no right
            goto col_check;
        }

    col_check:
        // Column check (same y): find range in colArr where a == y
        {
            int colL = lower_bound_a(colArr, m, y);
            int colR = upper_bound_a(colArr, m, y);
            if (colR - colL < 3) {
                // fewer than 3 in column -> can't have both above and below
                continue;
            }
            // inside colArr[colL..colR-1], search for this x (remember b is x here)
            int posX = lower_bound_b_range(colArr, colL, colR, x);
            if (!(posX < colR && colArr[posX].b == x)) {
                continue;
            }
            // need an element with smaller x (above) and larger x (below)
            if (posX > colL && posX + 1 < colR) {
                // both row and column conditions must hold — we already tested row condition above
                // but if we jumped to col_check via goto due to row failure, we must ensure row actually ok:
                // re-evaluate row condition here (safer)
                // Re-evaluate row existence check:
                int rowL2 = rowL, rowR2 = rowR; // from earlier
                int rowOk = 0;
                if (rowR2 - rowL2 >= 3) {
                    int posY2 = lower_bound_b_range(rowArr, rowL2, rowR2, y);
                    if (posY2 < rowR2 && rowArr[posY2].b == y && posY2 > rowL2 && posY2 + 1 < rowR2) rowOk = 1;
                }
                if (rowOk) covered++;
            }
        }
    }

    free(rowArr);
    free(colArr);
    return covered;
}