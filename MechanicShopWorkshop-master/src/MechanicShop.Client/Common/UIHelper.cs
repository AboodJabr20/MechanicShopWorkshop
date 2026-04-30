using MechanicShop.Contracts.Common;

using Microsoft.AspNetCore.Components;

namespace MechanicShop.Client.Common;

public static class UIHelper
{
    public static MarkupString GetStatusBadge(WorkOrderState? state)
    {
        return state switch
        {
            // Blue — future appointment not started yet
            WorkOrderState.Scheduled  => (MarkupString)"<span style='display:inline-flex;align-items:center;gap:.3rem;padding:.32rem .8rem;border-radius:99px;font-size:.82rem;font-weight:700;white-space:nowrap;background:rgba(99,102,241,0.13);color:#818cf8;border:1px solid rgba(99,102,241,0.35);'><i class='bi bi-calendar-check'></i> Scheduled</span>",

            // Orange — currently active, slightly smaller to keep on one line
            WorkOrderState.InProgress => (MarkupString)"<span style='display:inline-flex;align-items:center;gap:.3rem;padding:.28rem .7rem;border-radius:99px;font-size:.76rem;font-weight:700;white-space:nowrap;background:rgba(249,115,22,0.15);color:#fb923c;border:1px solid rgba(249,115,22,0.4);'><i class='bi bi-tools'></i> In Progress</span>",

            // Green — finished
            WorkOrderState.Completed  => (MarkupString)"<span style='display:inline-flex;align-items:center;gap:.3rem;padding:.32rem .8rem;border-radius:99px;font-size:.82rem;font-weight:700;white-space:nowrap;background:rgba(16,185,129,0.12);color:#34d399;border:1px solid rgba(16,185,129,0.3);'><i class='bi bi-check-all'></i> Completed</span>",

            // Red — cancelled
            WorkOrderState.Cancelled  => (MarkupString)"<span style='display:inline-flex;align-items:center;gap:.3rem;padding:.32rem .8rem;border-radius:99px;font-size:.82rem;font-weight:700;white-space:nowrap;background:rgba(239,68,68,0.12);color:#f87171;border:1px solid rgba(239,68,68,0.25);'><i class='bi bi-x-circle'></i> Cancelled</span>",

            _ => (MarkupString)"<span style='display:inline-flex;align-items:center;gap:.3rem;padding:.32rem .8rem;border-radius:99px;font-size:.82rem;font-weight:700;white-space:nowrap;background:rgba(100,116,139,0.12);color:#64748b;border:1px solid rgba(100,116,139,0.25);'><i class='bi bi-question-circle'></i> Unknown</span>"
        };
    }

    public static MarkupString GetServiceBadge(string? serviceName)
    {
        return serviceName switch
        {
            "Oil Change" => (MarkupString)"<span class='badge mx-1 text-bg-warning'><i class='bi bi-droplet'></i> Oil Change</span>",
            "Brake Replacement" => (MarkupString)"<span class='badge mx-1 text-bg-danger'><i class='bi bi-exclamation-triangle'></i> Brake Replacement</span>",
            "Tire Rotation" => (MarkupString)"<span class='badge mx-1 bg-info text-text-dark'><i class='bi bi-arrow-repeat'></i> Tire Rotation</span>",
            "Battery Replacement" => (MarkupString)"<span class='badge mx-1 text-bg-primary'><i class='bi bi-battery'></i> Battery Replacement</span>",
            "Wheel Alignment" => (MarkupString)"<span class='badge mx-1 text-bg-success'><i class='bi bi-compass'></i> Wheel Alignment</span>",
            "Air Conditioning Recharge" => (MarkupString)"<span class='badge mx-1 text-bg-secondary'><i class='bi bi-wind'></i> Air Conditioning Recharge</span>",
            "Spark Plug Replacement" => (MarkupString)"<span class='badge mx-1 text-bg-warning'><i class='bi bi-lightning'></i> Spark Plug Replacement</span>",
            "Engine Diagnostic" => (MarkupString)"<span class='badge mx-1 text-bg-info'><i class='bi bi-cpu'></i> Engine Diagnostic</span>",
            "Timing Belt Replacement" => (MarkupString)"<span class='badge mx-1 text-bg-primary'><i class='bi bi-gear'></i> Timing Belt Replacement</span>",
            "Transmission Fluid Change" => (MarkupString)"<span class='badge mx-1 text-bg-danger'><i class='bi bi-droplet-half'></i> Transmission Fluid Change</span>",
            _ => (MarkupString)"<span class='badge mx-1 text-bg-secondary'><i class='bi bi-question-circle'></i> Other Service</span>"
        };
    }

    public static string FormatCurrency(decimal amount)
    {
        return $"$ {amount:N0}";
    }
}