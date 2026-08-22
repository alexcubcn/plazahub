## MODIFIED Requirements

### Requirement: Angular Material configured as the UI component library
Angular Material SHALL be installed and configured with un tema personalizado definido en `theme.scss` e importado en `styles.scss`. El tema SHALL usar la paleta de colores PlazaHub definida en `design-tokens` spec: primary `#1E5FAD`, accent/tertiary `#00A878`. El tema SHALL ser Angular Material 3 (M3). Las variables CSS globales de `design-tokens` SHALL cargarse antes del tema Material para que los componentes puedan referenciarlas. Los módulos `MatSnackBarModule`, `MatDialogModule`, `MatButtonModule`, `MatIconModule` y `MatToolbarModule` SHALL estar disponibles en el shared module.

#### Scenario: Material components render with custom theme
- **WHEN** la aplicación Angular carga en un navegador
- **THEN** los componentes Angular Material SHALL renderizar usando la paleta PlazaHub (`#1E5FAD` como primary), no el tema índigo/rosa por defecto.

#### Scenario: Variables CSS disponibles globalmente
- **WHEN** cualquier componente usa `var(--ph-primary)` en sus estilos
- **THEN** el navegador SHALL resolver el valor `#1E5FAD` correctamente.
