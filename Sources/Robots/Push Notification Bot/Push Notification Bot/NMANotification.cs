// By Casey Watson
// http://www.caseywatson.com/
// Refactory and Modifications By Adriano Maia
// http://nma.usk.bz

using System;

// ReSharper disable once CheckNamespace

namespace NMALib {
    // ReSharper disable once InconsistentNaming
    public struct NMANotification {
        private const int DescriptionMaxLength = 10000;
        private const int EventMaxLength = 1000;

        private const string ExMsgDescriptionExceedsMaxLength =
            "Provided notification description exceeds the maximum allowed length [{0}]; unable to proceed.";

        private const string ExMsgDescriptionNotProvided =
            "Notification description not provided; unable to proceed.";

        private const string ExMsgEventExceedsMaxLength =
            "Provided notification event exceeds the maximum allowed length [{0}]; unable to proceed.";

        private const string ExMsgEventNotProvided =
            "Notification event not provided; unable to proceed.";

        public void Validate() {
            if (string.IsNullOrEmpty(Description))
                throw new InvalidOperationException(ExMsgDescriptionNotProvided);

            if (Description.Length > DescriptionMaxLength)
                throw new InvalidOperationException(string.Format(ExMsgDescriptionExceedsMaxLength, DescriptionMaxLength));

            if (string.IsNullOrEmpty(Event))
                throw new InvalidOperationException(ExMsgEventNotProvided);

            if (Event.Length > EventMaxLength)
                throw new InvalidOperationException(string.Format(ExMsgEventExceedsMaxLength, EventMaxLength));
        }

        public string Event { get; set; }
        public string Description { get; set; }

        public NMANotificationPriority Priority { get; set; }
    }
}