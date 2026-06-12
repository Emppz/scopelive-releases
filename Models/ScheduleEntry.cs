using System;

namespace KickMulti.Models
{
    public class ScheduleEntry
    {
        public int Id { get; set; }

        public int SlotId { get; set; }

        public string ChannelUrl { get; set; } = "";

        public string BackupChannelUrl { get; set; } = "";

        public DateTime ScheduleDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}