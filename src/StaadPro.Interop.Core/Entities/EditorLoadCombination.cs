using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Serialization;
using StaadPro.Interop.Core.Base;

namespace StaadPro.Interop.Core.Entities
{
    /// <summary>Represents a detached editor combination with an ID, a title and case/factor text.</summary>
    /// <remarks>Construction and parsing operate entirely on managed data. Combination creation uses its title, ID and parsed factors. Envelope creation uses its ID after validating the definition.</remarks>
    public sealed class EditorLoadCombination : LoadCombination, IEquatable<EditorLoadCombination>
    {
        /// <summary>Stores the combination identity, title and original text.</summary>
        /// <param name="id">Positive combination number for each definition retained for creation or envelope membership.</param>
        /// <param name="title">Literal combination title.</param>
        /// <param name="combinationText">Whitespace-separated pairs of case numbers and factors, such as <c>17 1.5 41 -0.75</c>. Use invariant-culture numbers.</param>
        /// <remarks>Parsing is deferred until <see cref="Factors"/> or <see cref="IsValid()"/> is used.</remarks>
        public EditorLoadCombination(int id, string title, string combinationText) : base(id, title)
        {
            CombinationText = combinationText;
        }

        /// <summary>Gets the original case/factor text.</summary>
        public string CombinationText { get; }

        /// <summary>Parses a new dictionary of case numbers and signed factors.</summary>
        /// <value>An independent dictionary. Blank text yields an empty dictionary.</value>
        /// <remarks>Numbers use invariant culture and a decimal point. Case numbers must be whole and fit in the nonnegative Int32 range. Factors must be finite. The validity predicate filters zero cases and factors.</remarks>
        /// <exception cref="InvalidOperationException">The text is null or contains an incomplete pair.</exception>
        /// <exception cref="FormatException">A numeric token, case number or factor is invalid.</exception>
        /// <exception cref="ArgumentException">A case number appears more than once.</exception>
        [JsonIgnore]
        public Dictionary<int, double> Factors
        {
            get
            {
                if (CombinationText is null)
                    throw new InvalidOperationException("Combination text is required.");

                string[] tokens = CombinationText.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length % 2 != 0)
                    throw new InvalidOperationException("Combination text must contain complete case and factor pairs.");

                var factors = new Dictionary<int, double>(tokens.Length / 2);
                for (int index = 0; index < tokens.Length; index += 2)
                {
                    double caseNumber = double.Parse(tokens[index], NumberStyles.Float, CultureInfo.InvariantCulture);
                    if (caseNumber < 0 || caseNumber > int.MaxValue || caseNumber != Math.Truncate(caseNumber))
                        throw new FormatException("Combination case numbers must be whole and fit in the nonnegative Int32 range.");

                    double factor = double.Parse(tokens[index + 1], NumberStyles.Float, CultureInfo.InvariantCulture);
                    if (!double.IsFinite(factor))
                        throw new FormatException("Combination factors must be finite.");

                    factors.Add((int)caseNumber, factor);
                }
                return factors;
            }
        }

        /// <summary>Checks whether the combination contains at least one pair and has only nonzero case numbers and factors.</summary>
        /// <returns><see langword="true"/> if the parsed pairs meet the predicate.</returns>
        /// <remarks>Checks the text independently of the combination ID or the current model. Parsing exceptions from <see cref="Factors"/> propagate.</remarks>
        public bool IsValid() => HasUsableFactors(Factors);

        internal static bool HasUsableFactors(Dictionary<int, double> factors)
        {
            foreach (KeyValuePair<int, double> pair in factors)
            {
                if (pair.Key == 0 || pair.Value == 0)
                    return false;
            }
            return factors.Count > 0;
        }

        /// <summary>Applies the case/factor validity predicate to a possibly null definition.</summary>
        /// <param name="loadCombination">Definition to check.</param>
        /// <returns><see langword="false"/> for a null definition. Otherwise the result of <see cref="IsValid()"/>.</returns>
        public static bool IsValid(EditorLoadCombination loadCombination) => loadCombination is not null && loadCombination.IsValid();

        /// <summary>Compares a combination's ID and original text with this definition.</summary>
        /// <param name="combination">Definition to compare.</param>
        /// <returns>Whether the two definitions have the same ID and text.</returns>
        public bool Equals(EditorLoadCombination combination) =>
            combination is not null && Id == combination.Id && CombinationText == combination.CombinationText;

        /// <summary>Compares an object with this combination by ID and original text.</summary>
        /// <param name="obj">Object to compare.</param>
        /// <returns>Whether the object is an editor combination with the same ID and text.</returns>
        public override bool Equals(object obj) => Equals(obj as EditorLoadCombination);

        /// <summary>Returns the combination number's hash code.</summary>
        /// <returns>The hash code of <see cref="LoadCombination.Id"/>.</returns>
        public override int GetHashCode() => Id.GetHashCode();

        /// <summary>Compares two editor combinations by ID and original text.</summary>
        /// <param name="left">First definition.</param>
        /// <param name="right">Second definition.</param>
        /// <returns>Whether the definitions are equal. Two null definitions compare equal.</returns>
        public static bool operator ==(EditorLoadCombination left, EditorLoadCombination right) =>
            ReferenceEquals(left, right) || (left is not null && left.Equals(right));

        /// <summary>Compares two editor combinations for inequality.</summary>
        /// <param name="left">First definition.</param>
        /// <param name="right">Second definition.</param>
        /// <returns>Whether the definitions differ.</returns>
        public static bool operator !=(EditorLoadCombination left, EditorLoadCombination right) => !(left == right);
    }
}
