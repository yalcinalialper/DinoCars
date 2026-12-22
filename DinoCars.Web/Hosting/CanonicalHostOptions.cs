namespace DinoCars.Web.Hosting
{
    /// <summary>The site's one official address. Set in Azure as Site__CanonicalHost.</summary>
    public sealed class CanonicalHostOptions
    {
        public const string SectionName = "Site";

        /// <summary>
        /// E.g. "www.dinocarsalken.be". Visitors to the same domain without "www." are sent there, so search
        /// engines see one site instead of two. Empty (local development) = no redirect.
        /// </summary>
        public string? CanonicalHost { get; set; }
    }
}
