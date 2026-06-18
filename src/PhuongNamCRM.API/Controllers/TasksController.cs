using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/tasks")]
[Authorize]
public class TasksController(ITaskRepository repo) : ControllerBase
{
    private int CurrentUserId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private bool IsManager =>
        User.IsInRole("QuanLy") || User.IsInRole("GiamDoc");

    // GET /api/v1/tasks
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilter filter, CancellationToken ct)
    {
        // Sales chỉ thấy task của mình, Quản lý thấy tất cả (nếu không filter theo user)
        if (!IsManager)
        {
            filter = filter with { AssignedUserId = CurrentUserId };
        }

        var (items, total) = await repo.GetPagedAsync(filter, ct);

        var dtos = items.Select(t => new AppTaskDto(
            t.TaskId,
            t.AssignedUserId,
            t.AssignedUser.FullName,
            t.Title,
            t.Description,
            t.DueDate,
            t.IsCompleted,
            t.RelatedCustomerId,
            t.RelatedCustomer?.FullName,
            t.CreatedAt,
            t.UpdatedAt
        ));

        return Ok(ApiResponse.Ok(new PagedResultDto<AppTaskDto>(dtos, total, filter.Page, filter.PageSize,
            (int)Math.Ceiling((double)total / filter.PageSize))));
    }

    // GET /api/v1/tasks/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(id, ct);
        if (task == null) return NotFound(ApiResponse.Fail("Không tìm thấy công việc."));

        if (!IsManager && task.AssignedUserId != CurrentUserId)
            return Forbid();

        var dto = new AppTaskDto(
            task.TaskId,
            task.AssignedUserId,
            task.AssignedUser.FullName,
            task.Title,
            task.Description,
            task.DueDate,
            task.IsCompleted,
            task.RelatedCustomerId,
            task.RelatedCustomer?.FullName,
            task.CreatedAt,
            task.UpdatedAt
        );

        return Ok(ApiResponse.Ok(dto));
    }

    // POST /api/v1/tasks
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto, CancellationToken ct)
    {
        var task = new AppTask
        {
            AssignedUserId = CurrentUserId,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            RelatedCustomerId = dto.RelatedCustomerId,
            IsCompleted = false
        };

        var created = await repo.CreateAsync(task, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.TaskId }, ApiResponse.Ok(created.TaskId, "Tạo công việc thành công."));
    }

    // PUT /api/v1/tasks/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(id, ct);
        if (task == null) return NotFound(ApiResponse.Fail("Không tìm thấy công việc."));

        if (!IsManager && task.AssignedUserId != CurrentUserId)
            return Forbid();

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;
        task.IsCompleted = dto.IsCompleted;
        task.RelatedCustomerId = dto.RelatedCustomerId;

        await repo.UpdateAsync(task, ct);
        return Ok(ApiResponse.OkMsg("Cập nhật công việc thành công."));
    }

    // DELETE /api/v1/tasks/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(id, ct);
        if (task == null) return NotFound(ApiResponse.Fail("Không tìm thấy công việc."));

        if (!IsManager && task.AssignedUserId != CurrentUserId)
            return Forbid();

        await repo.DeleteAsync(id, ct);
        return Ok(ApiResponse.OkMsg("Xóa công việc thành công."));
    }
    
    // PATCH /api/v1/tasks/{id}/toggle
    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> ToggleComplete(int id, CancellationToken ct)
    {
        var task = await repo.GetByIdAsync(id, ct);
        if (task == null) return NotFound(ApiResponse.Fail("Không tìm thấy công việc."));

        if (!IsManager && task.AssignedUserId != CurrentUserId)
            return Forbid();

        task.IsCompleted = !task.IsCompleted;
        await repo.UpdateAsync(task, ct);
        return Ok(ApiResponse.OkMsg(task.IsCompleted ? "Đã đánh dấu hoàn thành." : "Đã đánh dấu chưa hoàn thành."));
    }
}
