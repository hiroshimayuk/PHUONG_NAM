using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/projects")]
[Authorize]
public class ProjectsController(IProjectRepository repo) : ControllerBase
{
    // GET /api/v1/projects
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var projects = await repo.GetAllWithSubdivisionsAsync(ct);
        var dtos = projects.Select(p => new ProjectListItemDto(
            p.ProjectId, p.ProjectCode, p.ProjectName, p.Location, p.IsActive,
            p.Subdivisions.Count,
            p.Subdivisions.Sum(s => s.TotalUnits ?? 0),
            p.CreatedAt));
        return Ok(ApiResponse.Ok(dtos));
    }

    // GET /api/v1/projects/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));

        var dto = new
        {
            project.ProjectId,
            project.ProjectCode,
            project.ProjectName,
            project.Location,
            project.TotalArea,
            project.LegalStatus,
            project.StartDate,
            project.IsActive,
            project.CreatedAt,
            Subdivisions = project.Subdivisions.Select(s => new SubdivisionDto(
                s.SubdivisionId, s.ProjectId, s.SubdivisionCode, s.SubdivisionName,
                s.TotalUnits, s.Description, 0)) // PropertyCount sẽ query riêng nếu cần
        };
        return Ok(ApiResponse.Ok(dto));
    }

    // POST /api/v1/projects
    [HttpPost]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> Create([FromBody] CreateProjectDto dto, CancellationToken ct)
    {
        var project = new Project
        {
            ProjectCode = dto.ProjectCode,
            ProjectName = dto.ProjectName,
            Location = dto.Location,
            TotalArea = dto.TotalArea,
            LegalStatus = dto.LegalStatus,
            StartDate = dto.StartDate,
            IsActive = true,
        };
        var created = await repo.CreateAsync(project, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.ProjectId },
            ApiResponse.Ok(created.ProjectId, "Tạo dự án thành công."));
    }

    // POST /api/v1/projects/{id}/subdivisions
    [HttpPost("{id:int}/subdivisions")]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> AddSubdivision(int id, [FromBody] CreateSubdivisionDto dto, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));

        var sub = new Subdivision
        {
            ProjectId = id,
            SubdivisionCode = dto.SubdivisionCode,
            SubdivisionName = dto.SubdivisionName,
            TotalUnits = dto.TotalUnits,
            Description = dto.Description,
        };
        var created = await repo.AddSubdivisionAsync(sub, ct);
        return Ok(ApiResponse.Ok(created.SubdivisionId, "Thêm phân khu thành công."));
    }
    // PUT /api/v1/projects/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProjectDto dto, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));

        project.ProjectCode = dto.ProjectCode;
        project.ProjectName = dto.ProjectName;
        project.Location = dto.Location;
        project.TotalArea = dto.TotalArea;
        project.LegalStatus = dto.LegalStatus;
        project.StartDate = dto.StartDate;

        await repo.UpdateAsync(project, ct);
        return Ok(ApiResponse.Ok("Cập nhật dự án thành công."));
    }

    // DELETE /api/v1/projects/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));
        if (project.Subdivisions.Any(s => s.Properties.Count > 0))
            return BadRequest(ApiResponse.Fail("Không thể xóa dự án đã có bất động sản."));

        await repo.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok("Xóa dự án thành công."));
    }

    // PUT /api/v1/projects/{id}/subdivisions/{subId}
    [HttpPut("{id:int}/subdivisions/{subId:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> UpdateSubdivision(int id, int subId, [FromBody] CreateSubdivisionDto dto, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));

        var sub = project.Subdivisions.FirstOrDefault(s => s.SubdivisionId == subId);
        if (sub is null) return NotFound(ApiResponse.Fail("Không tìm thấy phân khu."));

        sub.SubdivisionCode = dto.SubdivisionCode;
        sub.SubdivisionName = dto.SubdivisionName;
        sub.TotalUnits = dto.TotalUnits;
        sub.Description = dto.Description;

        await repo.UpdateSubdivisionAsync(sub, ct);
        return Ok(ApiResponse.Ok("Cập nhật phân khu thành công."));
    }

    // DELETE /api/v1/projects/{id}/subdivisions/{subId}
    [HttpDelete("{id:int}/subdivisions/{subId:int}")]
    [Authorize(Roles = "QuanLy,GiamDoc")]
    public async Task<IActionResult> DeleteSubdivision(int id, int subId, CancellationToken ct)
    {
        var project = await repo.GetByIdAsync(id, ct);
        if (project is null) return NotFound(ApiResponse.Fail("Không tìm thấy dự án."));

        var sub = project.Subdivisions.FirstOrDefault(s => s.SubdivisionId == subId);
        if (sub is null) return NotFound(ApiResponse.Fail("Không tìm thấy phân khu."));
        if (sub.Properties.Count > 0)
            return BadRequest(ApiResponse.Fail("Không thể xóa phân khu đã có bất động sản."));

        await repo.DeleteSubdivisionAsync(subId, ct);
        return Ok(ApiResponse.Ok("Xóa phân khu thành công."));
    }
}
