using Office.DataAccess.Models;
using Office.DTO.Task;
using Office.DTO.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office.Provider {
    public class TaskProvider : BaseProvider {

        #region singleton
        private static TaskProvider _instance = new TaskProvider();

        public static TaskProvider GetSingleton() {  return _instance; }
        
        private TaskProvider() { }
        #endregion

        public IndexTaskDTO GetTask(string? username, int page) {
            IndexTaskDTO dto;
            using (var dbContext = new OfficeContext()) {
                var query = dbContext.Tasks.AsQueryable();
                if (!string.IsNullOrEmpty(username)) {
                    var emp = dbContext.Accounts.SingleOrDefault(x => x.Username == username);
                    query = query.Where(t => t.TaskRecieverId == emp.EmployeeId || t.TaskGiverId == emp.EmployeeId);
                }               

                var totalPages = GetTotalPages(query.Count());
                query = query.Skip(GetSkip(page)).Take((int)_rowPerPage);
                dto = new IndexTaskDTO {
                    Table = query
                    .OrderByDescending(t => t.TaskDate)
                    .AsEnumerable()
                    .Select(t => new RowTaskDTO {
                        TaskId = t.TaskId,
                        TaskName = t.TaskName,
                        TaskDate = ToIndoDate(t.TaskDate)
                    }).ToList(),
                    TotalPages = totalPages
                };
            }
            return dto;
        }

        public TaskDetailDTO GetTaskDetail(string taskId) {
            TaskDetailDTO dto;
            using (var dbContext = new OfficeContext()) {
                var selectedTask = dbContext.Tasks.SingleOrDefault(t => t.TaskId == taskId);
                var selectedTaskReciever = dbContext.Employees.SingleOrDefault(recv => recv.EmployeeId == selectedTask.TaskRecieverId);
                var selectedTaskGiver = dbContext.Employees.SingleOrDefault(give => give.EmployeeId == selectedTask.TaskGiverId);
                dto = new TaskDetailDTO {
                    TaskID = selectedTask.TaskId,
                    TaskName = selectedTask.TaskName,
                    TaskDate = ToIndoDate(selectedTask.TaskDate),
                    TaskGiver = GetFullName(selectedTaskGiver.FirstName, selectedTaskGiver.MiddleName, selectedTaskGiver.LastName),
                    TaskReciever = GetFullName(selectedTaskReciever.FirstName, selectedTaskReciever.MiddleName, selectedTaskReciever.LastName)
                };
            }
            return dto;
        }

        public DataAccess.Models.Task AssignNewTask(InsertTaskDTO dto) {
            var entity = new DataAccess.Models.Task {
                TaskName = dto.TaskName,
                TaskDate = HTMLDateToDatabase(dto.TaskDate),
                TaskGiverId = dto.TaskGiver,
                TaskRecieverId = dto.TaskReciever
            };

            using (var dbContext = new OfficeContext()) {
                int count = dbContext.Tasks.Count();
                entity.TaskId = GetTaskId(dto.TaskName, count);
                var result = dbContext.Tasks.Add(entity).Entity;
                dbContext.SaveChanges();
                return result;
            }
        }
    }
}
