using Content.Shared.Cargo.Components;
using Content.Shared.DragDrop;
using Content.Shared.Medical.HealthAnalyzer;
using Robust.Shared.Timing;
using YamlDotNet.Core;

namespace Content.Shared._SV.MedicalScanner;

public sealed partial class SVMedicalScannerSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;

    public override void Update(float frameTime)
    {
        // base.Update(frameTime);

        var scannerQuery = EntityQueryEnumerator<SVMedicalScannerComponent, TransformComponent>();
        while (scannerQuery.MoveNext(out var scanner, out var component, out var transform))
        {
            if (component.NextUpdate > _timing.CurTime || component.ScannedEntity is not { } patient)
                continue;

            component.NextUpdate = _timing.CurTime + component.UpdateInterval;

            if (Deleted(patient))
            {
                StopAnalyzingEntity((scanner, component));
                continue;
            }

            component.IsScannerActive = true;
            DirtyFields(scanner, component, null, nameof(component.IsScannerActive), nameof(component.NextUpdate));
            // UpdateUi((scanner, component));
        }
    }

    private void OnDragDroppedOn(EntityUid uid, SVMedicalScannerComponent component, ref DragDropTargetEvent args)
    {

    }

    private void BeginScanningEntity(Entity<SVMedicalScannerComponent> scanner, EntityUid target)
    {
        scanner.Comp.ScannedEntity = target;
        scanner.Comp.IsScannerActive = true;
        scanner.Comp.NextUpdate = _timing.CurTime + scanner.Comp.UpdateInterval;

        Dirty(scanner);
        // UpdateUI(scanner);
    }

    private void StopAnalyzingEntity(Entity<SVMedicalScannerComponent> scanner)
    {
        if (scanner.Comp.ScannedEntity == null && !scanner.Comp.IsScannerActive)
            return;

        scanner.Comp.ScannedEntity = null;
        scanner.Comp.IsScannerActive = false;
        scanner.Comp.NextUpdate = TimeSpan.Zero;
        Dirty(scanner);
        // UpdateUi(scanner);
    }
}
