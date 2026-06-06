using System;

namespace ConnectHub.Models
{
    public class FriendRequest
    {
        public string FromUser { get; set; }
        public string ToUser { get; set; }
        public DateTime SentAt { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime Timestamp { get; set; }

        public FriendRequest()
        {
            SentAt = DateTime.Now;
            Status = RequestStatus.Pending;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{FromUser} → {ToUser} ({Status})";
        }
    }

    public enum RequestStatus
    {
        Pending,
        Accepted,
        Declined
    }
}