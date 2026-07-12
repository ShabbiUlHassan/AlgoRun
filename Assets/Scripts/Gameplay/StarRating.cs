namespace AlgoRun.Gameplay
{
    /// <summary>
    /// Pure scoring rule that converts how many WRONG pushes the player attempted into
    /// a 1-3 star rating. Kept static and side-effect free so it can be unit-tested in
    /// isolation.
    ///
    /// Move count can no longer be used for scoring: SortManager only ever accepts a
    /// push that matches the taught algorithm's exact next step, so every accepted swap
    /// is optimal by construction and the player can never take more than the minimum
    /// number of moves. The only remaining signal of skill is how many invalid attempts
    /// (rejected pushes) it took to get there.
    ///
    ///   3 stars – solved with zero mistakes
    ///   2 stars – a handful of mistakes (up to <see cref="TwoStarMistakeLimit"/>)
    ///   1 star  – more mistakes than that
    /// </summary>
    public static class StarRating
    {
        public const int MaxStars = 3;

        /// <summary>Mistakes at or below this count still earn 2 stars.</summary>
        public const int TwoStarMistakeLimit = 3;

        public static int Evaluate(int mistakes)
        {
            if (mistakes <= 0)
            {
                return 3;
            }

            if (mistakes <= TwoStarMistakeLimit)
            {
                return 2;
            }

            return 1;
        }
    }
}
