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
}
