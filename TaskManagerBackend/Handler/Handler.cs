using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TaskManagerBackend.Data;
using TaskManagerBackend.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskManagerBackend.Handler
{
    public class Handler
    {
        private readonly TaskContext _context;

        public Handler(TaskContext context)
        {
                
        }
        public async Task<List<TaskItem>> BulkUpdateHandler(BulkUpdateDTO data)
        {
            List<long> notFoundTasks = [];
            List<TaskItem> updatedTasks = [];
            foreach (var id in data.Ids)
            {
                var t = await _context.Tasks.FindAsync(id);
                if (t == null)
                {
                    notFoundTasks.Add(id);
                    continue;
                }
                t.Status = Models.TaskStatus.DONE;
                updatedTasks.Add(t);
            }
            await _context.SaveChangesAsync();

            if (updatedTasks.Count < 1)
            {
                throw new KeyNotFoundException("no tasks found for provided ids");
                //return NotFound("no tasks found for provided ids");
            }
            if (notFoundTasks.Count > 0)
            {

                //List<TaskItem> res = notFoundTasks.Select(x => new TaskItem() { Id = x, } ); //[.. updatedTasks];

                return updatedTasks;
            }

            return updatedTasks;
        }
        
    }
}

