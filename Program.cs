//*****************************************************************************
//** 2438. Range Product Queries of Powers                          leetcode **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
#define MOD 1000000007

int* productQueries(int n, int** queries, int queriesSize, int* queriesColSize, int* returnSize)
{
    int* retval = (int*)malloc(sizeof(int) * queriesSize);
    *returnSize = queriesSize;

    int* hashbrown = (int*)malloc(sizeof(int) * 32); 
    int hbSize = 0;
    int rep = 1;
    while (n > 0)
    {
        if (n % 2 == 1)
        {
            hashbrown[hbSize++] = rep;
        }
        n /= 2;
        rep *= 2;
    }

    for (int i = 0; i < queriesSize; i++)
    {
        long long cur = 1;
        int start = queries[i][0];
        int end = queries[i][1];
        for (int j = start; j <= end; j++)
        {
            cur = (cur * hashbrown[j]) % MOD;
        }
        retval[i] = (int)cur;
    }

    free(hashbrown);
    return retval;
}