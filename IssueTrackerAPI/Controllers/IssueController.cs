using Microsoft.AspNetCore.Mvc;
using IssueTrackerAPI.Data;
using IssueTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;
using IssueTrackerAPI.DTOs;


namespace IssueTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IssueController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Issue
     [HttpGet]
public async Task<ActionResult<IEnumerable<IssueDTO>>> GetIssues()
{
    var issues = await _context.Issues
        .Include(i => i.User)
        .Select(i => new IssueDTO
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            Status = i.Status,
            Priority = i.Priority,
            UserName = i.User != null ? i.User.Name : ""
        })
        .ToListAsync();

    return issues;
}


        // GET: api/Issue/5
       [HttpGet("{id}")]
public async Task<ActionResult<Issue>> GetIssue(int id)
{
    var issue = await _context.Issues
        .Include(i => i.User)
        .FirstOrDefaultAsync(i => i.Id == id);

    if (issue == null)
        return NotFound();

    return issue;
}


        // POST: api/Issue
        [HttpPost]
        public async Task<ActionResult<Issue>> CreateIssue(Issue issue)
        {
            _context.Issues.Add(issue);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, issue);
        }

        // PUT: api/Issue/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateIssue(int id, Issue issue)
        {
            if (id != issue.Id)
                return BadRequest();

            _context.Entry(issue).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Issue/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIssue(int id)
        {
            var issue = await _context.Issues.FindAsync(id);

            if (issue == null)
                return NotFound();

            _context.Issues.Remove(issue);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
