using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionApp.Domain
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public string AssignmentName { get; set; }
        public int CreatedByAccountId { get; set; }
        public string AssignmentExtension { get; set; }
        public float Grade { get; set; }
        public float AiDetectionScore { get; set; }
        public string SubmissionExtension { get; set; }

        public Assignment(int assignmentId, int createdByAccountId, string assignmentName, string assignmentExtension, float grade, float aiDetectionScore, string submissionExtension)
        {
            AssignmentId = assignmentId;
            AssignmentName = assignmentName;
            CreatedByAccountId = createdByAccountId;
            AssignmentExtension = assignmentExtension;
            Grade = grade;
            AiDetectionScore = aiDetectionScore;
            SubmissionExtension = submissionExtension;
        }
    }

}
