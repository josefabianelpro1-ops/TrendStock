using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TrendStock
{
    public partial class Form1 : Form
    {
        // Barra superior compartida
        private Panel pnlTopBar = null!;
        private GradientButton btnVolver = null!;
        private Label lblTopStore = null!;
        private Label lblTopScreen = null!;
        private Label lblRolUsuario = null!;
        private Panel pnlContenido = null!;

        // Controles Login
        private TextBox txtLoginUser = null!;
        private TextBox txtLoginPass = null!;
        private Label lblLoginError = null!;

        // Controles Usuarios
        private TextBox txtEmpId = null!, txtEmpNombre = null!, txtEmpCargo = null!, txtEmpSucursal = null!;
        private TextBox txtEmpCorreo = null!, txtEmpTel = null!, txtEmpUser = null!, txtEmpPass = null!, txtEmpPass2 = null!;
        private Button btnRolAdmin = null!, btnRolEmpleado = null!;
        private string rolSeleccionado = "Admin";

        // Controles Inventario
        private TextBox txtBuscarInv = null!;
        private DataGridView dgvInv = null!;
        private GradientButton btnIrEditarInv = null!;

        // Controles Editar Inventario
        private string? idProductoEditando = null;
        private TextBox txtProdNombre = null!, txtProdTallas = null!, txtProdColores = null!, txtProdPrecio = null!, txtProdStock = null!;
        private DataGridView dgvEditInv = null!;

        // Controles Ventas
        private ComboBox cmbVentaProd = null!, cmbVentaTalla = null!;
        private NumericUpDown numVentaCant = null!;
        private Label lblDetalleVentaInfo = null!, lblResumenArticulos = null!, lblResumenSubtotal = null!, lblResumenTotal = null!;
        private DataGridView dgvCarrito = null!;
        private readonly List<ItemCarrito> carrito = new List<ItemCarrito>();

        // Controles Pago
        private string modoPago = "efectivo";
        private bool tarjetaAprobada = true;
        private Label lblPagoTitulo = null!, lblPagoTotal = null!, lblPagoCubierto = null!, lblPagoResta = null!, lblPagoCambio = null!;
        private Panel pnlBloqueEfectivo = null!, pnlBloqueTarjeta = null!;
        private TextBox txtEfectivoAplicar = null!, txtEfectivoRecibido = null!, txtTarjetaMonto = null!, txtVoucher = null!;
        private Button btnEstatusTarjeta = null!;
        private GradientButton btnConfirmarCobro = null!;

        // Controles Corte X y Corte Z
        private readonly List<Denominacion> denomCX = DatosMemoria.CrearDenominacionesBase();
        private readonly List<Denominacion> denomCZ = DatosMemoria.CrearDenominacionesBase();

        // Controles Historial
        private DateTimePicker dtpDesde = null!, dtpHasta = null!;
        private DataGridView dgvHistorial = null!;
        private bool historialDesdeMenu = false;

        private string pantallaActual = "login";

        public Form1()
        {
            Text = "TrendStock - Software de Gestión de Inventario para Tiendas de Ropa";
            Size = new Size(1180, 740);
            MinimumSize = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            InicializarLayoutBase();
            MostrarLogin();
        }

        private void InicializarLayoutBase()
        {
            pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.White,
                Visible = false
            };

            btnVolver = new GradientButton
            {
                Text = "← Regresar",
                Location = new Point(24, 24),
                Size = new Size(175, 36),
                Radio = 18
            };
            btnVolver.Click += (s, e) => AccionVolver();

            lblTopStore = new Label
            {
                Text = "TIENDA DE ROPA",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(520, 26),
                Location = new Point(320, 12)
            };

            lblTopScreen = new Label
            {
                Text = "Menu principal",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(520, 26),
                Location = new Point(320, 40)
            };

            Button btnHamburger = new Button
            {
                Text = "☰",
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Size = new Size(36, 30),
                Location = new Point(1095, 8),
                Cursor = Cursors.Hand
            };
            btnHamburger.FlatAppearance.BorderSize = 0;
            btnHamburger.Click += (s, e) => { if (DatosMemoria.UsuarioActual != null) MostrarMenuPrincipal(); };

            lblRolUsuario = new Label
            {
                Text = "👤 Admin",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Size = new Size(180, 26),
                Location = new Point(950, 42)
            };

            pnlTopBar.Controls.AddRange(new Control[] { btnVolver, lblTopStore, lblTopScreen, btnHamburger, lblRolUsuario });

            pnlContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };

            Controls.Add(pnlContenido);
            Controls.Add(pnlTopBar);
        }

        private void CambiarVista(string nombreVista, string storeTitle, string screenTitle, string textoVolver)
        {
            pantallaActual = nombreVista;
            pnlContenido.Controls.Clear();

            if (nombreVista == "login")
            {
                pnlTopBar.Visible = false;
                return;
            }

            pnlTopBar.Visible = true;
            lblTopStore.Text = storeTitle;
            lblTopScreen.Text = screenTitle;
            btnVolver.Text = textoVolver;
            lblRolUsuario.Text = $"👤 {DatosMemoria.UsuarioActual?.Rol ?? "Usuario"}";
        }

        private void AccionVolver()
        {
            if (pantallaActual == "menu")
            {
                DatosMemoria.UsuarioActual = null;
                MostrarLogin();
            }
            else if (pantallaActual == "editar_inv")
            {
                MostrarInventario();
            }
            else if (pantallaActual == "corte_x" || pantallaActual == "pago")
            {
                MostrarVentas();
            }
            else if (pantallaActual == "historial")
            {
                if (historialDesdeMenu) MostrarMenuPrincipal();
                else MostrarVentas();
            }
            else
            {
                MostrarMenuPrincipal();
            }
        }

        // ==================== 1. LOGIN ====================
        private void MostrarLogin()
        {
            CambiarVista("login", "", "", "");

            Panel wrapper = new Panel { Size = new Size(460, 480), Location = new Point((ClientSize.Width - 460) / 2, 55) };

            Label lblBienvenida = new Label
            {
                Text = "Bienvenido al sistema de gestion, inventario y ventas.",
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(460, 24),
                Location = new Point(0, 0)
            };

            Label lblMarca = new Label
            {
                Text = "TIENDA DE ROPA",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(460, 36),
                Location = new Point(0, 26)
            };

            Panel card = new Panel
            {
                Size = new Size(440, 360),
                Location = new Point(10, 75),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Label lblSub = new Label { Text = "Ingresa tus datos", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(35, 25), AutoSize = true };
            Label lblU = new Label { Text = "Usuario", Location = new Point(35, 70), AutoSize = true };
            txtLoginUser = new TextBox { Location = new Point(35, 92), Size = new Size(365, 30), Font = new Font("Segoe UI", 11F) };

            Label lblP = new Label { Text = "Contraseña", Location = new Point(35, 138), AutoSize = true };
            txtLoginPass = new TextBox { Location = new Point(35, 160), Size = new Size(365, 30), Font = new Font("Segoe UI", 11F), UseSystemPasswordChar = true };

            lblLoginError = new Label
            {
                Text = "Combinación de usuario y contraseña incorrecta   ✕",
                BackColor = Color.FromArgb(238, 238, 238),
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(365, 36),
                Location = new Point(35, 204),
                Visible = false
            };

            GradientButton btnEntrar = new GradientButton
            {
                Text = "Iniciar sesion",
                Location = new Point(35, 252),
                Size = new Size(365, 42),
                Radio = 21
            };
            btnEntrar.Click += (s, e) => IntentarLogin();

            Label lblDemo = new Label
            {
                Text = "Demo: admin / 1234  |  empleado / 1234",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5F),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(365, 22),
                Location = new Point(35, 306)
            };

            card.Controls.AddRange(new Control[] { lblSub, lblU, txtLoginUser, lblP, txtLoginPass, lblLoginError, btnEntrar, lblDemo });
            wrapper.Controls.AddRange(new Control[] { lblBienvenida, lblMarca, card });
            pnlContenido.Controls.Add(wrapper);
        }

        private void IntentarLogin()
        {
            var user = DatosMemoria.Usuarios.FirstOrDefault(u =>
                u.NombreUsuario.Equals(txtLoginUser.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
                u.Contrasena == txtLoginPass.Text);

            if (user == null)
            {
                lblLoginError.Visible = true;
                return;
            }

            lblLoginError.Visible = false;
            DatosMemoria.UsuarioActual = user;
            MostrarMenuPrincipal();
        }

        // ==================== 2. MENÚ PRINCIPAL ====================
        private void MostrarMenuPrincipal()
        {
            CambiarVista("menu", "", "Menu principal", "Cerrar sesion");

            Panel grid = new Panel { Size = new Size(560, 240), Location = new Point((ClientSize.Width - 560) / 2, 70) };

            GradientButton btnInv = new GradientButton { Text = "Inventario", Location = new Point(20, 20), Size = new Size(240, 56), Radio = 14 };
            btnInv.Click += (s, e) => MostrarInventario();

            GradientButton btnVen = new GradientButton { Text = "Ventas", Location = new Point(300, 20), Size = new Size(240, 56), Radio = 14 };
            btnVen.Click += (s, e) => MostrarVentas();

            grid.Controls.Add(btnInv);
            grid.Controls.Add(btnVen);

            if (DatosMemoria.UsuarioActual?.Rol == "Admin")
            {
                GradientButton btnCrear = new GradientButton { Text = "Crear cuenta", Location = new Point(20, 115), Size = new Size(240, 56), Radio = 14 };
                btnCrear.Click += (s, e) => MostrarCrearCuenta();

                GradientButton btnRep = new GradientButton { Text = "Reportes de ventas", Location = new Point(300, 115), Size = new Size(240, 56), Radio = 14 };
                btnRep.Click += (s, e) => MostrarHistorial(true);

                grid.Controls.Add(btnCrear);
                grid.Controls.Add(btnRep);
            }

            pnlContenido.Controls.Add(grid);
        }

        // ==================== 3. GESTIÓN DE USUARIOS (ADMIN) ====================
        private void MostrarCrearCuenta()
        {
            CambiarVista("usuarios", "TIENDA DE ROPA", "Gestion de Usuarios y Cuentas de Empleados", "← Regresar");

            Panel box = new Panel { Size = new Size(680, 740), Location = new Point((ClientSize.Width - 680) / 2, 10) };

            Label lblH1 = new Label { Text = "Formulario de Registro de Empleado", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, 5), AutoSize = true };
            Label lblSub = new Label { Text = "Completa la informacion para dar de alta al nuevo usuario", ForeColor = Color.DimGray, Location = new Point(0, 28), AutoSize = true };

            Button btnAuto = new Button
            {
                Text = "Auto-generar ID",
                BackColor = UiStyle.LilaTabla,
                ForeColor = UiStyle.MoradoOscuro,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(150, 34),
                Location = new Point(520, 8)
            };
            btnAuto.FlatAppearance.BorderSize = 0;
            btnAuto.Click += (s, e) => txtEmpId.Text = $"EMP - 2026-{(DatosMemoria.Usuarios.Count + 41):000}";

            int y = 65;
            txtEmpId = AgregarCampoUsuario(box, "ID de Empleado *", $"EMP - 2026-{(DatosMemoria.Usuarios.Count + 41):000}", ref y);
            txtEmpNombre = AgregarCampoUsuario(box, "Nombre Completo *", "", ref y);
            txtEmpCargo = AgregarCampoUsuario(box, "Rol / Cargo en POS *", "", ref y);
            txtEmpSucursal = AgregarCampoUsuario(box, "Sucursal Asignada *", "Sucursal Centro #104", ref y);
            txtEmpCorreo = AgregarCampoUsuario(box, "Correo Electrónico *", "", ref y);
            txtEmpTel = AgregarCampoUsuario(box, "Teléfono / Celular *", "", ref y);
            txtEmpUser = AgregarCampoUsuario(box, "Usuario POS *", "", ref y);
            txtEmpPass = AgregarCampoUsuario(box, "Contraseña *", "", ref y, true);
            txtEmpPass2 = AgregarCampoUsuario(box, "Confirmar Contraseña *", "", ref y, true);

            Label lblRoles = new Label { Text = "Roles", Font = new Font("Segoe UI", 16F), Location = new Point(0, y + 4), AutoSize = true };
            y += 40;

            btnRolAdmin = new Button { Text = "Admin", TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Size = new Size(670, 44), Location = new Point(0, y) };
            btnRolAdmin.FlatAppearance.BorderSize = 0;
            btnRolAdmin.Click += (s, e) => SeleccionarRol("Admin");
            y += 46;

            btnRolEmpleado = new Button { Text = "Empleado", TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Size = new Size(670, 44), Location = new Point(0, y) };
            btnRolEmpleado.FlatAppearance.BorderSize = 0;
            btnRolEmpleado.Click += (s, e) => SeleccionarRol("Empleado");
            y += 52;

            GradientButton btnLimpiar = new GradientButton { Text = "Limpiar", ColorInicio = Color.FromArgb(124, 58, 237), ColorFin = Color.FromArgb(216, 180, 254), Size = new Size(670, 32), Location = new Point(0, y), Radio = 16 };
            btnLimpiar.Click += (s, e) =>
            {
                txtEmpNombre.Clear(); txtEmpCargo.Clear(); txtEmpCorreo.Clear();
                txtEmpTel.Clear(); txtEmpUser.Clear(); txtEmpPass.Clear(); txtEmpPass2.Clear();
            };
            y += 38;

            GradientButton btnGuardar = new GradientButton { Text = "Guardar y Crear Cuenta", Size = new Size(670, 44), Location = new Point(0, y), Radio = 10 };
            btnGuardar.Click += (s, e) => GuardarNuevoEmpleado();

            box.Controls.AddRange(new Control[] { lblH1, lblSub, btnAuto, lblRoles, btnRolAdmin, btnRolEmpleado, btnLimpiar, btnGuardar });
            SeleccionarRol("Admin");
            pnlContenido.Controls.Add(box);
        }

        private TextBox AgregarCampoUsuario(Panel parent, string etiqueta, string valorInicial, ref int y, bool esPass = false)
        {
            Label lbl = new Label { Text = etiqueta, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(0, y), AutoSize = true };
            TextBox txt = new TextBox { Text = valorInicial, Location = new Point(0, y + 20), Size = new Size(670, 26), Font = new Font("Segoe UI", 10F), UseSystemPasswordChar = esPass };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            y += 54;
            return txt;
        }

        private void SeleccionarRol(string rol)
        {
            rolSeleccionado = rol;
            btnRolAdmin.BackColor = rol == "Admin" ? UiStyle.MoradoOscuro : Color.FromArgb(229, 231, 235);
            btnRolAdmin.ForeColor = rol == "Admin" ? Color.White : Color.Black;
            btnRolEmpleado.BackColor = rol == "Empleado" ? UiStyle.MoradoOscuro : Color.FromArgb(229, 231, 235);
            btnRolEmpleado.ForeColor = rol == "Empleado" ? Color.White : Color.Black;
        }

        private void GuardarNuevoEmpleado()
        {
            if (string.IsNullOrWhiteSpace(txtEmpId.Text) || string.IsNullOrWhiteSpace(txtEmpNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEmpCargo.Text) || string.IsNullOrWhiteSpace(txtEmpSucursal.Text) ||
                string.IsNullOrWhiteSpace(txtEmpCorreo.Text) || string.IsNullOrWhiteSpace(txtEmpTel.Text) ||
                string.IsNullOrWhiteSpace(txtEmpUser.Text) || string.IsNullOrWhiteSpace(txtEmpPass.Text))
            {
                MessageBox.Show("Completa todos los campos obligatorios (*).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtEmpPass.Text != txtEmpPass2.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (DatosMemoria.Usuarios.Any(u => u.NombreUsuario.Equals(txtEmpUser.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("NO repetir usuarios: ese nombre de usuario ya está registrado.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DatosMemoria.Usuarios.Add(new Usuario
            {
                Id = txtEmpId.Text.Trim(),
                Nombre = txtEmpNombre.Text.Trim(),
                Cargo = txtEmpCargo.Text.Trim(),
                Sucursal = txtEmpSucursal.Text.Trim(),
                Correo = txtEmpCorreo.Text.Trim(),
                Telefono = txtEmpTel.Text.Trim(),
                NombreUsuario = txtEmpUser.Text.Trim(),
                Contrasena = txtEmpPass.Text,
                Rol = rolSeleccionado
            });

            MessageBox.Show($"Cuenta '{txtEmpUser.Text.Trim()}' ({rolSeleccionado}) registrada correctamente.", "TrendStock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MostrarMenuPrincipal();
        }

        // ==================== 4. GESTIÓN DE INVENTARIO ====================
        private void MostrarInventario()
        {
            CambiarVista("inventario", "", "Gestion de Inventario de Productos", "← Regresar");

            Panel cont = new Panel { Size = new Size(1020, 560), Location = new Point((ClientSize.Width - 1020) / 2, 10) };

            txtBuscarInv = new TextBox
            {
                PlaceholderText = "Buscar Producto...",
                BackColor = UiStyle.GrisInput,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                Size = new Size(260, 28),
                Location = new Point(760, 8)
            };
            txtBuscarInv.TextChanged += (s, e) => CargarTablaInventario();

            dgvInv = new DataGridView { Location = new Point(0, 46), Size = new Size(1020, 410) };
            UiStyle.EstilizarTabla(dgvInv);
            dgvInv.Columns.Add("Id", "ID");
            dgvInv.Columns.Add("Producto", "Producto");
            dgvInv.Columns.Add("Tallas", "Tallas");
            dgvInv.Columns.Add("Colores", "Colores");
            dgvInv.Columns.Add("Precios", "Precios");
            dgvInv.Columns["Id"]!.FillWeight = 45;

            CargarTablaInventario();
            cont.Controls.Add(txtBuscarInv);
            cont.Controls.Add(dgvInv);

            if (DatosMemoria.UsuarioActual?.Rol == "Admin")
            {
                btnIrEditarInv = new GradientButton
                {
                    Text = "Editar Inventario",
                    Size = new Size(250, 42),
                    Location = new Point(385, 475),
                    Radio = 21
                };
                btnIrEditarInv.Click += (s, e) => MostrarEditarInventario();
                cont.Controls.Add(btnIrEditarInv);
            }

            pnlContenido.Controls.Add(cont);
        }

        private void CargarTablaInventario()
        {
            dgvInv.Rows.Clear();
            string q = txtBuscarInv?.Text.Trim().ToLower() ?? "";
            foreach (var p in DatosMemoria.Productos.Where(x => x.Nombre.ToLower().Contains(q) || x.Id.Contains(q)))
            {
                dgvInv.Rows.Add(p.Id, p.Nombre, p.Tallas, p.Colores, $"${p.Precio:N0}");
            }
        }

        // ==================== 5. GESTIONAR Y EDITAR INVENTARIO (ADMIN) ====================
        private void MostrarEditarInventario()
        {
            CambiarVista("editar_inv", "", "Gestionar y Editar Inventario", "← Regresar");

            Panel cont = new Panel { Size = new Size(1080, 560), Location = new Point((ClientSize.Width - 1080) / 2, 10) };

            Label lblForm = new Label { Text = "Agregar - Editar Producto", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(0, 8), AutoSize = true };

            int y = 42;
            txtProdNombre = CrearInputGris(cont, "Nombre del producto", ref y);
            txtProdTallas = CrearInputGris(cont, "Tallas:", ref y, "S, M, L, XL");
            txtProdColores = CrearInputGris(cont, "Colores:", ref y);
            txtProdPrecio = CrearInputGris(cont, "Precio:", ref y);
            txtProdStock = CrearInputGris(cont, "Stock disponible:", ref y, "15");

            GradientButton btnAdd = new GradientButton { Text = "Agregar producto", Size = new Size(260, 38), Location = new Point(0, y + 8), Radio = 19 };
            btnAdd.Click += (s, e) => GuardarProductoInventario(false);

            GradientButton btnSave = new GradientButton { Text = "Guardar cambios", ColorInicio = UiStyle.LilaTabla, ColorFin = UiStyle.LilaTabla, ForeColor = UiStyle.MoradoOscuro, Size = new Size(260, 38), Location = new Point(0, y + 54), Radio = 19 };
            btnSave.Click += (s, e) => GuardarProductoInventario(true);

            GradientButton btnClear = new GradientButton { Text = "Limpiar / Cancelar", ColorInicio = UiStyle.LilaTabla, ColorFin = UiStyle.LilaTabla, ForeColor = UiStyle.MoradoOscuro, Size = new Size(260, 38), Location = new Point(0, y + 100), Radio = 19 };
            btnClear.Click += (s, e) => LimpiarFormProducto();

            dgvEditInv = new DataGridView { Location = new Point(285, 8), Size = new Size(790, 510) };
            UiStyle.EstilizarTabla(dgvEditInv);
            dgvEditInv.Columns.Add("Id", "ID");
            dgvEditInv.Columns.Add("Producto", "Producto");
            dgvEditInv.Columns.Add("Tallas", "Tallas");
            dgvEditInv.Columns.Add("Colores", "Colores");
            dgvEditInv.Columns.Add("Precios", "Precios");
            dgvEditInv.Columns["Id"]!.FillWeight = 40;

            var colEditar = new DataGridViewButtonColumn { Name = "Editar", HeaderText = "Acciones", Text = "Editar", UseColumnTextForButtonValue = true, FillWeight = 55 };
            var colEliminar = new DataGridViewButtonColumn { Name = "Eliminar", HeaderText = "", Text = "Eliminar", UseColumnTextForButtonValue = true, FillWeight = 60 };
            dgvEditInv.Columns.Add(colEditar);
            dgvEditInv.Columns.Add(colEliminar);

            dgvEditInv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string id = dgvEditInv.Rows[e.RowIndex].Cells["Id"].Value?.ToString() ?? "";
                var prod = DatosMemoria.Productos.FirstOrDefault(x => x.Id == id);
                if (prod == null) return;

                if (dgvEditInv.Columns[e.ColumnIndex].Name == "Editar")
                {
                    idProductoEditando = prod.Id;
                    txtProdNombre.Text = prod.Nombre;
                    txtProdTallas.Text = prod.Tallas;
                    txtProdColores.Text = prod.Colores;
                    txtProdPrecio.Text = prod.Precio.ToString("0.00");
                    txtProdStock.Text = prod.Stock.ToString();
                }
                else if (dgvEditInv.Columns[e.ColumnIndex].Name == "Eliminar")
                {
                    if (MessageBox.Show($"¿Eliminar {prod.Nombre}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        DatosMemoria.Productos.Remove(prod);
                        CargarTablaEditarInv();
                    }
                }
            };

            CargarTablaEditarInv();
            cont.Controls.AddRange(new Control[] { lblForm, btnAdd, btnSave, btnClear, dgvEditInv });
            pnlContenido.Controls.Add(cont);
        }

        private TextBox CrearInputGris(Panel parent, string label, ref int y, string def = "")
        {
            Label l = new Label { Text = label, Location = new Point(0, y), AutoSize = true };
            TextBox t = new TextBox { Text = def, BackColor = UiStyle.GrisInput, BorderStyle = BorderStyle.FixedSingle, Location = new Point(0, y + 20), Size = new Size(260, 26) };
            parent.Controls.Add(l);
            parent.Controls.Add(t);
            y += 54;
            return t;
        }

        private void CargarTablaEditarInv()
        {
            dgvEditInv.Rows.Clear();
            foreach (var p in DatosMemoria.Productos)
            {
                dgvEditInv.Rows.Add(p.Id, p.Nombre, p.Tallas, p.Colores, $"${p.Precio:N0}");
            }
        }

        private void GuardarProductoInventario(bool esEdicion)
        {
            if (string.IsNullOrWhiteSpace(txtProdNombre.Text) || string.IsNullOrWhiteSpace(txtProdTallas.Text) ||
                string.IsNullOrWhiteSpace(txtProdColores.Text) || !decimal.TryParse(txtProdPrecio.Text, out decimal precio) ||
                !int.TryParse(txtProdStock.Text, out int stock))
            {
                MessageBox.Show("NO guardar productos incompletos: llena todos los campos correctamente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (precio < 0 || stock < 0)
            {
                MessageBox.Show("NO aceptar precios negativos ni stock menor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (esEdicion)
            {
                var prod = DatosMemoria.Productos.FirstOrDefault(x => x.Id == idProductoEditando);
                if (prod == null)
                {
                    MessageBox.Show("Selecciona primero 'Editar' en un producto de la tabla.");
                    return;
                }
                prod.Nombre = txtProdNombre.Text.Trim();
                prod.Tallas = txtProdTallas.Text.Trim();
                prod.Colores = txtProdColores.Text.Trim();
                prod.Precio = precio;
                prod.Stock = stock;
            }
            else
            {
                string nuevoId = (DatosMemoria.Productos.Count + 1).ToString("000");
                DatosMemoria.Productos.Add(new Producto
                {
                    Id = nuevoId,
                    Nombre = txtProdNombre.Text.Trim(),
                    Tallas = txtProdTallas.Text.Trim(),
                    Colores = txtProdColores.Text.Trim(),
                    Precio = precio,
                    Stock = stock
                });
            }

            LimpiarFormProducto();
            CargarTablaEditarInv();
        }

        private void LimpiarFormProducto()
        {
            idProductoEditando = null;
            txtProdNombre.Clear();
            txtProdTallas.Text = "S, M, L, XL";
            txtProdColores.Clear();
            txtProdPrecio.Clear();
            txtProdStock.Text = "15";
        }

        // ==================== 6. MÓDULO DE VENTAS ====================
        private void MostrarVentas()
        {
            CambiarVista("ventas", "", "Modulo de Ventas", "← Regresar");

            Panel cont = new Panel { Size = new Size(1090, 570), Location = new Point((ClientSize.Width - 1090) / 2, 6) };

            GradientButton btnHist = new GradientButton { Text = "Historial de venta", Size = new Size(195, 36), Location = new Point(890, 4), Radio = 18 };
            btnHist.Click += (s, e) => MostrarHistorial(false);

            Label lblAg = new Label { Text = "Agregar producto a la cuenta", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(0, 12), AutoSize = true };

            cmbVentaProd = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(0, 36), Size = new Size(270, 28) };
            foreach (var p in DatosMemoria.Productos)
            {
                cmbVentaProd.Items.Add($"{p.Id} - {p.Nombre} (${p.Precio}) [Stock: {p.Stock}]");
            }
            if (cmbVentaProd.Items.Count > 0) cmbVentaProd.SelectedIndex = 0;

            cmbVentaTalla = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(0, 72), Size = new Size(170, 28) };
            cmbVentaTalla.Items.AddRange(new object[] { "S", "M", "L", "XL" });
            cmbVentaTalla.SelectedIndex = 1;

            numVentaCant = new NumericUpDown { Minimum = 1, Maximum = 99, Value = 1, Location = new Point(180, 72), Size = new Size(90, 28) };

            string numVend = DatosMemoria.UsuarioActual?.Id.Split('-').LastOrDefault() ?? "003";
            lblDetalleVentaInfo = new Label
            {
                BackColor = UiStyle.GrisInput,
                Padding = new Padding(10),
                Size = new Size(270, 66),
                Location = new Point(0, 110),
                Text = $"Detalles de venta:\nVenta numero: {(DatosMemoria.Tickets.Count + 1):000}\nNumero de Vendedor: {numVend}"
            };

            GradientButton btnAgregarItem = new GradientButton { Text = "Agregar", Size = new Size(270, 36), Location = new Point(0, 186), Radio = 18 };
            btnAgregarItem.Click += (s, e) => AgregarProductoCarrito();

            Label lblResTit = new Label { Text = "Resumen de pago:", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Location = new Point(0, 236), AutoSize = true };
            lblResumenArticulos = new Label { Text = "Total de productos: 0 articulos", Location = new Point(0, 264), Size = new Size(270, 22) };
            lblResumenSubtotal = new Label { Text = "Subtotal: $0.00", Location = new Point(0, 290), Size = new Size(270, 22) };
            lblResumenTotal = new Label { Text = "Total: $0.00", Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(0, 322), Size = new Size(270, 28) };

            GradientButton btnEf = new GradientButton { Text = "Pago en\nefectivo", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Size = new Size(85, 52), Location = new Point(0, 365), Radio = 10 };
            btnEf.Click += (s, e) => AbrirProcesarPago("efectivo");

            GradientButton btnTj = new GradientButton { Text = "Pago con\ntarjeta", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Size = new Size(85, 52), Location = new Point(92, 365), Radio = 10 };
            btnTj.Click += (s, e) => AbrirProcesarPago("tarjeta");

            GradientButton btnMx = new GradientButton { Text = "Pago\nparcial", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Size = new Size(85, 52), Location = new Point(184, 365), Radio = 10 };
            btnMx.Click += (s, e) => AbrirProcesarPago("mixto");

            dgvCarrito = new DataGridView { Location = new Point(295, 50), Size = new Size(790, 410) };
            UiStyle.EstilizarTabla(dgvCarrito);
            dgvCarrito.Columns.Add("Id", "ID");
            dgvCarrito.Columns.Add("Producto", "Producto");
            dgvCarrito.Columns.Add("Tallas", "Tallas");
            dgvCarrito.Columns.Add("Colores", "Colores");
            dgvCarrito.Columns.Add("Cantidad", "Cantidad");
            dgvCarrito.Columns.Add("Precios", "Precios");
            dgvCarrito.Columns["Id"]!.FillWeight = 40;
            dgvCarrito.Columns["Cantidad"]!.FillWeight = 55;

            var colRemover = new DataGridViewButtonColumn { Name = "Remover", HeaderText = "Acciones", Text = "Remover", UseColumnTextForButtonValue = true, FillWeight = 65 };
            dgvCarrito.Columns.Add(colRemover);
            dgvCarrito.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvCarrito.Columns[e.ColumnIndex].Name == "Remover")
                {
                    carrito.RemoveAt(e.RowIndex);
                    RefrescarCarrito();
                }
            };

            GradientButton btnCX = new GradientButton { Text = "Corte X", Size = new Size(210, 40), Location = new Point(430, 480), Radio = 20 };
            btnCX.Click += (s, e) => MostrarCorteX();

            GradientButton btnCZ = new GradientButton { Text = "Corte Z", Size = new Size(210, 40), Location = new Point(675, 480), Radio = 20 };
            btnCZ.Click += (s, e) => MostrarCorteZ();

            cont.Controls.AddRange(new Control[] { btnHist, lblAg, cmbVentaProd, cmbVentaTalla, numVentaCant, lblDetalleVentaInfo, btnAgregarItem, lblResTit, lblResumenArticulos, lblResumenSubtotal, lblResumenTotal, btnEf, btnTj, btnMx, dgvCarrito, btnCX, btnCZ });
            RefrescarCarrito();
            pnlContenido.Controls.Add(cont);
        }

        private void AgregarProductoCarrito()
        {
            if (DatosMemoria.TurnoCerradoZ)
            {
                MessageBox.Show("El turno actual ya fue cerrado con Corte Z. Las ventas están bloqueadas.", "Caja Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (cmbVentaProd.SelectedIndex < 0) return;

            var prod = DatosMemoria.Productos[cmbVentaProd.SelectedIndex];
            int cant = (int)numVentaCant.Value;

            if (prod.Stock <= 0 || cant > prod.Stock)
            {
                MessageBox.Show("NO vender sin inventario: existencias insuficientes.", "Stock Agotado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existente = carrito.FirstOrDefault(c => c.Id == prod.Id && c.Talla == cmbVentaTalla.Text);
            if (existente != null) existente.Cantidad += cant;
            else
            {
                carrito.Add(new ItemCarrito
                {
                    Id = prod.Id,
                    Nombre = prod.Nombre,
                    Talla = cmbVentaTalla.Text,
                    Colores = prod.Colores,
                    Cantidad = cant,
                    Precio = prod.Precio
                });
            }
            RefrescarCarrito();
        }

        private void RefrescarCarrito()
        {
            dgvCarrito.Rows.Clear();
            foreach (var item in carrito)
            {
                dgvCarrito.Rows.Add(item.Id, item.Nombre, item.Talla, item.Colores, item.Cantidad, $"${item.Precio:N0}");
            }
            int arts = carrito.Sum(x => x.Cantidad);
            decimal total = carrito.Sum(x => x.Subtotal);
            lblResumenArticulos.Text = $"Total de productos:     {arts} articulos";
            lblResumenSubtotal.Text = $"Subtotal:                     ${total:N2}";
            lblResumenTotal.Text = $"Total:          ${total:N2}";
        }

        // ==================== 7. PROCESAR PAGO (EFECTIVO / TARJETA / MIXTO) ====================
        private void AbrirProcesarPago(string tipo)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("NO vender carritos vacíos: agrega al menos un producto.", "Carrito Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            modoPago = tipo;
            tarjetaAprobada = true;
            decimal total = carrito.Sum(x => x.Subtotal);

            CambiarVista("pago", "", "", "← Regresar");

            Panel card = new Panel { Size = new Size(620, 520), Location = new Point((ClientSize.Width - 620) / 2, 12), BorderStyle = BorderStyle.FixedSingle };

            lblPagoTitulo = new Label
            {
                Text = tipo == "efectivo" ? "Procesar Pago en Efectivo" : (tipo == "tarjeta" ? "Procesar Pago con Tarjeta" : "Procesar Pago mixto"),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(600, 32),
                Location = new Point(10, 16)
            };

            Label lblTotTxt = new Label { Text = "Total a pagar:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(45, 64), AutoSize = true };
            lblPagoTotal = new Label { Text = $"${total:N2}", BackColor = UiStyle.LilaFondo, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(230, 30), Location = new Point(335, 58) };

            pnlBloqueEfectivo = new Panel { Location = new Point(45, 96), Size = new Size(520, 96), Visible = tipo != "tarjeta" };
            Label lblEfSec = new Label { Text = "EFECTIVO", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(0, 2), AutoSize = true };
            Label lblEfAp = new Label { Text = "Pagar con efectivo:", Location = new Point(0, 28), AutoSize = true };
            txtEfectivoAplicar = new TextBox { Text = total.ToString("0.00"), BackColor = UiStyle.LilaFondo, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Center, Location = new Point(290, 24), Size = new Size(230, 26) };
            Label lblEfRec = new Label { Text = "Efectivo recibido:", Location = new Point(0, 62), AutoSize = true };
            txtEfectivoRecibido = new TextBox { Text = total.ToString("0.00"), BackColor = UiStyle.LilaFondo, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Center, Location = new Point(290, 58), Size = new Size(230, 26) };
            txtEfectivoRecibido.TextChanged += (s, e) => RecalcularPago();
            pnlBloqueEfectivo.Controls.AddRange(new Control[] { lblEfSec, lblEfAp, txtEfectivoAplicar, lblEfRec, txtEfectivoRecibido });

            pnlBloqueTarjeta = new Panel { Location = new Point(45, tipo == "mixto" ? 194 : 100), Size = new Size(520, 145), Visible = tipo != "efectivo" };
            Label lblTjSec = new Label { Text = "TARJETA", Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(0, 2), AutoSize = true };
            Label lblTjM = new Label { Text = "Pagar con tarjeta:", Location = new Point(0, 28), AutoSize = true };
            txtTarjetaMonto = new TextBox { Text = total.ToString("0.00"), BackColor = UiStyle.LilaFondo, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Center, Location = new Point(290, 24), Size = new Size(230, 26) };
            txtTarjetaMonto.TextChanged += (s, e) => RecalcularPago();

            Label lblTermHint = new Label { Text = "Inserte, deslice o acerque la tarjeta a la terminal...", Font = new Font("Segoe UI", 9F, FontStyle.Italic), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(520, 22), Location = new Point(0, 60) };
            Label lblV = new Label { Text = "Numero de Autorizacion / Voucher :", Font = new Font("Segoe UI", 8.5F), Location = new Point(10, 88), AutoSize = true };
            txtVoucher = new TextBox { Text = "849204", BackColor = UiStyle.LilaFondo, BorderStyle = BorderStyle.FixedSingle, TextAlign = HorizontalAlignment.Center, Location = new Point(10, 108), Size = new Size(220, 28) };

            Label lblEstTit = new Label { Text = "ESTATUS DE TRANSACCION", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(290, 88), AutoSize = true };
            btnEstatusTarjeta = new Button
            {
                Text = "Aprobada   ✓",
                BackColor = UiStyle.LilaFondo,
                ForeColor = Color.FromArgb(22, 163, 74),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold | FontStyle.Italic),
                Location = new Point(290, 106),
                Size = new Size(230, 30),
                Cursor = Cursors.Hand
            };
            btnEstatusTarjeta.FlatAppearance.BorderSize = 0;
            btnEstatusTarjeta.Click += (s, e) =>
            {
                tarjetaAprobada = !tarjetaAprobada;
                btnEstatusTarjeta.Text = tarjetaAprobada ? "Aprobada   ✓" : "Declinada   ✕";
                btnEstatusTarjeta.ForeColor = tarjetaAprobada ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
                RecalcularPago();
            };

            pnlBloqueTarjeta.Controls.AddRange(new Control[] { lblTjSec, lblTjM, txtTarjetaMonto, lblTermHint, lblV, txtVoucher, lblEstTit, btnEstatusTarjeta });

            if (tipo == "mixto")
            {
                decimal mitad = Math.Floor(total / 2m);
                txtEfectivoAplicar.Text = mitad.ToString("0.00");
                txtEfectivoRecibido.Text = mitad.ToString("0.00");
                txtTarjetaMonto.Text = (total - mitad).ToString("0.00");
            }

            Label lblResSub = new Label { Text = "Resumen de pago", TextAlign = ContentAlignment.MiddleCenter, Size = new Size(520, 22), Location = new Point(45, 345) };
            Label lblMcTxt = new Label { Text = "MONTO CUBIERTO:", Location = new Point(45, 376), AutoSize = true };
            lblPagoCubierto = new Label { Text = "$0.00", BackColor = UiStyle.LilaFondo, Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(230, 28), Location = new Point(335, 372) };

            Label lblRestaTxt = new Label { Text = "RESTA POR PAGAR:", Font = new Font("Segoe UI", 8.5F), Location = new Point(45, 408), AutoSize = true };
            lblPagoResta = new Label { Text = "$0.00", BackColor = UiStyle.LilaFondo, Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(230, 28), Location = new Point(45, 428) };

            Label lblCambioTxt = new Label { Text = "CAMBIO:", Font = new Font("Segoe UI", 8.5F), Location = new Point(335, 408), AutoSize = true };
            lblPagoCambio = new Label { Text = "$0.00", BackColor = UiStyle.LilaFondo, Font = new Font("Segoe UI", 10F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(230, 28), Location = new Point(335, 428) };

            btnConfirmarCobro = new GradientButton { Text = "Confirmar y Cobrar", Size = new Size(230, 38), Location = new Point(45, 468), Radio = 19 };
            btnConfirmarCobro.Click += (s, e) => ConfirmarCobro();

            GradientButton btnCancelarPago = new GradientButton { Text = "Cancelar", ColorInicio = Color.LightGray, ColorFin = Color.LightGray, ForeColor = Color.FromArgb(55, 65, 81), Size = new Size(230, 38), Location = new Point(335, 468), Radio = 19 };
            btnCancelarPago.Click += (s, e) => MostrarVentas();

            card.Controls.AddRange(new Control[] { lblPagoTitulo, lblTotTxt, lblPagoTotal, pnlBloqueEfectivo, pnlBloqueTarjeta, lblResSub, lblMcTxt, lblPagoCubierto, lblRestaTxt, lblPagoResta, lblCambioTxt, lblPagoCambio, btnConfirmarCobro, btnCancelarPago });
            RecalcularPago();
            pnlContenido.Controls.Add(card);
        }

        private void RecalcularPago()
        {
            decimal total = carrito.Sum(x => x.Subtotal);
            decimal ef = modoPago != "tarjeta" && decimal.TryParse(txtEfectivoRecibido.Text, out decimal eVal) ? eVal : 0m;
            decimal tj = (modoPago != "efectivo" && tarjetaAprobada && decimal.TryParse(txtTarjetaMonto.Text, out decimal tVal)) ? tVal : 0m;

            decimal cubiertoBruto = ef + tj;
            decimal cubierto = Math.Min(cubiertoBruto, total);
            decimal resta = Math.Max(total - cubiertoBruto, 0m);
            decimal cambio = Math.Max(cubiertoBruto - total, 0m);

            lblPagoCubierto.Text = $"${cubierto:N2}";
            lblPagoResta.Text = $"${resta:N2}";
            lblPagoCambio.Text = $"${cambio:N2}";

            bool declinada = modoPago != "efectivo" && !tarjetaAprobada;
            btnConfirmarCobro.Enabled = !declinada && resta <= 0.009m;
            btnConfirmarCobro.Text = declinada ? "Confirmar" : "Confirmar y Cobrar";
            btnConfirmarCobro.Invalidate();
        }

        private void ConfirmarCobro()
        {
            decimal total = carrito.Sum(x => x.Subtotal);
            foreach (var item in carrito)
            {
                var p = DatosMemoria.Productos.FirstOrDefault(x => x.Id == item.Id);
                if (p != null) p.Stock = Math.Max(0, p.Stock - item.Cantidad);
            }

            string numTkt = $"Tkt-{(DatosMemoria.Tickets.Count + 1):000}";
            string metodo = modoPago == "efectivo" ? "Efectivo" : (modoPago == "tarjeta" ? "Tarjeta" : "Mixto");

            DatosMemoria.Tickets.Insert(0, new TicketVenta
            {
                Ticket = numTkt,
                Fecha = DateTime.Now,
                Empleado = DatosMemoria.UsuarioActual?.Nombre ?? "Empleado",
                MetodoPago = metodo,
                Total = total,
                Detalles = carrito.ToList()
            });

            carrito.Clear();
            MessageBox.Show($"Venta {numTkt} procesada y registrada correctamente.", "Cobro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MostrarVentas();
        }

        // ==================== 8. CORTE X (ARQUEO PARCIAL) ====================
        private void MostrarCorteX()
        {
            CambiarVista("corte_x", "TIENDA DE ROPA", "Modulo de Arqueo Parcial - Corte x", "← Regresar");

            decimal ventasEf = DatosMemoria.Tickets.Where(t => t.MetodoPago == "Efectivo").Sum(t => t.Total);
            decimal ventasTj = DatosMemoria.Tickets.Where(t => t.MetodoPago != "Efectivo").Sum(t => t.Total);
            decimal fondo = 1000m;
            decimal esperado = fondo + ventasEf;
            decimal contado = denomCX.Sum(d => d.Subtotal);
            decimal diff = contado - esperado;

            Panel cont = new Panel { Size = new Size(1080, 560), Location = new Point((ClientSize.Width - 1080) / 2, 6) };

            Label lblFecha = new Label { Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Location = new Point(0, 4), AutoSize = true };

            Panel pnlIzq = new Panel { Location = new Point(0, 30), Size = new Size(490, 500), BorderStyle = BorderStyle.FixedSingle };
            Label lblInfo = new Label
            {
                Location = new Point(14, 14),
                Size = new Size(460, 470),
                Font = new Font("Segoe UI", 10F),
                Text =
                    $"INFORMACION DE SESION\n" +
                    $"Nombre de Cajero: {DatosMemoria.UsuarioActual?.Nombre}\n" +
                    $"Turno: 01  |  Caja #01  |  Inicio: 08:00 AM\n\n" +
                    $"VENTAS POR SEPARADO\n" +
                    $"• Ventas en Efectivo:  ${ventasEf:N2}\n" +
                    $"• Ventas por Tarjeta:  ${ventasTj:N2}\n" +
                    $"• Total Transaccionado: ${(ventasEf + ventasTj):N2}\n\n" +
                    $"BALANZA DE EFECTIVO\n" +
                    $"• Fondo Inicial (Caja):      ${fondo:N2}\n" +
                    $"• + Ventas Efectivo:         ${ventasEf:N2}\n" +
                    $"• Total Efectivo Esperado:   ${esperado:N2}\n" +
                    $"• Total Real Contado:        ${contado:N2}\n" +
                    $"• {(diff >= 0 ? "Sobrante" : "Faltante")} de Efectivo:     ${Math.Abs(diff):N2}\n\n" +
                    $"TOTAL EFECTIVO FINAL CONTADO: ${contado:N2}"
            };
            pnlIzq.Controls.Add(lblInfo);

            DataGridView dgvDenom = new DataGridView { Location = new Point(510, 30), Size = new Size(560, 430) };
            UiStyle.EstilizarTabla(dgvDenom);
            dgvDenom.Columns.Add("Tipo", "TIPO");
            dgvDenom.Columns.Add("Denom", "DENOMINACION");
            dgvDenom.Columns.Add("Cant", "CANTIDAD");
            dgvDenom.Columns.Add("Sub", "SUBTOTAL");
            dgvDenom.Columns.Add(new DataGridViewButtonColumn { Name = "Editar", HeaderText = "Acciones", Text = "Editar", UseColumnTextForButtonValue = true });

            foreach (var d in denomCX)
            {
                dgvDenom.Rows.Add(d.Tipo, $"${d.Valor:N2}", d.Cantidad, $"${d.Subtotal:N2}");
            }

            dgvDenom.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvDenom.Columns[e.ColumnIndex].Name == "Editar")
                {
                    var d = denomCX[e.RowIndex];
                    string val = Microsoft.VisualBasic.Interaction.InputBox($"Cantidad física de {d.Tipo} de ${d.Valor:N2}:", "Editar Conteo", d.Cantidad.ToString());
                    if (int.TryParse(val, out int nuevaCant) && nuevaCant >= 0)
                    {
                        d.Cantidad = nuevaCant;
                        MostrarCorteX();
                    }
                }
            };

            Button btnImprimir = new Button
            {
                Text = "Imprimir Reporte",
                BackColor = Color.FromArgb(15, 23, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(190, 40),
                Location = new Point(880, 475)
            };
            btnImprimir.Click += (s, e) =>
            {
                DatosMemoria.HistorialCortes.Insert(0, new RegistroCorte { Tipo = "Corte X", Hora = DateTime.Now.ToString("HH:mm"), Empleado = DatosMemoria.UsuarioActual?.Nombre ?? "", EfectivoEsperado = contado });
                MessageBox.Show($"REPORTE CORTE X\nCajero: {DatosMemoria.UsuarioActual?.Nombre}\nEsperado: ${esperado:N2}\nContado: ${contado:N2}", "Corte X Impreso");
            };

            cont.Controls.AddRange(new Control[] { lblFecha, pnlIzq, dgvDenom, btnImprimir });
            pnlContenido.Controls.Add(cont);
        }

        // ==================== 9. CORTE Z (CIERRE DEFINITIVO) ====================
        private void MostrarCorteZ()
        {
            CambiarVista("corte_z", "TIENDA DE ROPA", "Modulo de Arqueo y Liquidacion de Turno - Corte z", "← Regresar");

            decimal ventasEf = DatosMemoria.Tickets.Where(t => t.MetodoPago == "Efectivo").Sum(t => t.Total);
            decimal ventasTj = DatosMemoria.Tickets.Where(t => t.MetodoPago != "Efectivo").Sum(t => t.Total);
            decimal fondo = 1000m;
            decimal esperado = fondo + ventasEf;
            decimal contado = denomCZ.Sum(d => d.Subtotal);
            decimal diff = contado - esperado;

            Panel cont = new Panel { Size = new Size(1080, 560), Location = new Point((ClientSize.Width - 1080) / 2, 6) };

            DataGridView dgvDenomZ = new DataGridView { Location = new Point(0, 25), Size = new Size(540, 430) };
            UiStyle.EstilizarTabla(dgvDenomZ);
            dgvDenomZ.Columns.Add("Tipo", "TIPO");
            dgvDenomZ.Columns.Add("Denom", "DENOMINACION");
            dgvDenomZ.Columns.Add("Cant", "CANTIDAD");
            dgvDenomZ.Columns.Add("Sub", "SUBTOTAL");
            dgvDenomZ.Columns.Add(new DataGridViewButtonColumn { Name = "Editar", HeaderText = "Acciones", Text = "Editar", UseColumnTextForButtonValue = true });

            foreach (var d in denomCZ)
            {
                dgvDenomZ.Rows.Add(d.Tipo, $"${d.Valor:N2}", d.Cantidad, $"${d.Subtotal:N2}");
            }

            dgvDenomZ.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvDenomZ.Columns[e.ColumnIndex].Name == "Editar")
                {
                    var d = denomCZ[e.RowIndex];
                    string val = Microsoft.VisualBasic.Interaction.InputBox($"Cantidad física de {d.Tipo} de ${d.Valor:N2}:", "Editar Conteo Z", d.Cantidad.ToString());
                    if (int.TryParse(val, out int nuevaCant) && nuevaCant >= 0)
                    {
                        d.Cantidad = nuevaCant;
                        MostrarCorteZ();
                    }
                }
            };

            Label lblPieZ = new Label
            {
                Text = $"Total Efectivo Contado: ${contado:N2}  (Suma total del arqueo de billetes y monedas)",
                BackColor = UiStyle.LilaFondo,
                ForeColor = UiStyle.MoradoOscuro,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(540, 36),
                Location = new Point(0, 466)
            };

            Panel pnlDer = new Panel { Location = new Point(560, 25), Size = new Size(510, 480), BorderStyle = BorderStyle.FixedSingle };
            Label lblResZ = new Label
            {
                Location = new Point(16, 14),
                Size = new Size(475, 290),
                Font = new Font("Segoe UI", 10F),
                Text =
                    $"RESUMEN DEL TURNO (FOLIO: Z-20261208-01)\n" +
                    $"Cajero: {DatosMemoria.UsuarioActual?.Nombre}  |  Sucursal: Centro #104\n" +
                    $"Estado de Corte: {(DatosMemoria.TurnoCerradoZ ? "CERRADO DEFINITIVAMENTE" : "En proceso")}\n\n" +
                    $"• Fondo de Caja Inicial:       ${fondo:N2}\n" +
                    $"• Ventas en Efectivo:          ${ventasEf:N2}\n" +
                    $"• Ventas con Tarjeta:          ${ventasTj:N2}\n" +
                    $"• EFECTIVO ESPERADO EN CAJA:   ${esperado:N2}\n" +
                    $"• EFECTIVO ENCONTRADO EN CAJA: ${contado:N2}\n" +
                    $"• TOTAL TRANSACCIONADO:        ${(ventasEf + ventasTj):N2}\n" +
                    $"• Diferencia de Conteo:        ${diff:N2}"
            };

            Button btnCerrarZ = new Button
            {
                Text = "Procesar y cerrar caja (Corte Z)",
                BackColor = Color.FromArgb(74, 222, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Size = new Size(475, 42),
                Location = new Point(16, 320)
            };
            btnCerrarZ.FlatAppearance.BorderSize = 0;
            btnCerrarZ.Click += (s, e) =>
            {
                if (MessageBox.Show("¡Advertencia de cierre definitivo! ¿Procesar Corte Z y bloquear ventas del turno?", "Corte Z", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DatosMemoria.TurnoCerradoZ = true;
                    DatosMemoria.HistorialCortes.Insert(0, new RegistroCorte { Tipo = "Corte Z", Hora = DateTime.Now.ToString("HH:mm"), Empleado = DatosMemoria.UsuarioActual?.Nombre ?? "", EfectivoEsperado = contado });
                    MostrarCorteZ();
                }
            };

            GradientButton btnVistaPreviaZ = new GradientButton { Text = "Vista previa de Ticket de Corte Z", Size = new Size(475, 38), Location = new Point(16, 372), Radio = 10 };
            btnVistaPreviaZ.Click += (s, e) => MessageBox.Show(lblResZ.Text, "Vista Previa Ticket Corte Z");

            pnlDer.Controls.AddRange(new Control[] { lblResZ, btnCerrarZ, btnVistaPreviaZ });
            cont.Controls.AddRange(new Control[] { dgvDenomZ, lblPieZ, pnlDer });
            pnlContenido.Controls.Add(cont);
        }

        // ==================== 10. HISTORIAL DE VENTAS ====================
        private void MostrarHistorial(bool desdeMenu)
        {
            historialDesdeMenu = desdeMenu;
            CambiarVista("historial", "TIENDA DE ROPA", "Historial de Ventas", "← Regresar");

            Panel cont = new Panel { Size = new Size(1040, 560), Location = new Point((ClientSize.Width - 1040) / 2, 10) };

            Panel barraFiltro = new Panel { Size = new Size(1040, 48), Location = new Point(0, 6), BorderStyle = BorderStyle.FixedSingle };
            Label lblF = new Label { Text = "Filtrar por rango:  Desde", Location = new Point(14, 14), AutoSize = true };
            dtpDesde = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 1, 1), Location = new Point(175, 11), Size = new Size(120, 26) };
            Label lblH = new Label { Text = "hasta", Location = new Point(310, 14), AutoSize = true };
            dtpHasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 12, 31), Location = new Point(360, 11), Size = new Size(120, 26) };

            dtpDesde.ValueChanged += (s, e) => CargarTablaHistorial();
            dtpHasta.ValueChanged += (s, e) => CargarTablaHistorial();
            barraFiltro.Controls.AddRange(new Control[] { lblF, dtpDesde, lblH, dtpHasta });

            dgvHistorial = new DataGridView { Location = new Point(0, 68), Size = new Size(1040, 460) };
            UiStyle.EstilizarTabla(dgvHistorial);
            dgvHistorial.Columns.Add("Ticket", "Ticket");
            dgvHistorial.Columns.Add("Fecha", "Fecha / Hora");
            dgvHistorial.Columns.Add("Empleado", "Empleado");
            dgvHistorial.Columns.Add("Metodo", "Metodo de Pago");
            dgvHistorial.Columns.Add("Total", "Total");
            dgvHistorial.Columns.Add(new DataGridViewButtonColumn { Name = "Imprimir", HeaderText = "Acciones", Text = "Imprimir", UseColumnTextForButtonValue = true, FillWeight = 60 });
            dgvHistorial.Columns.Add(new DataGridViewButtonColumn { Name = "Detalles", HeaderText = "", Text = "Detalles", UseColumnTextForButtonValue = true, FillWeight = 60 });

            dgvHistorial.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string col = dgvHistorial.Columns[e.ColumnIndex].Name;
                if (col == "Imprimir" || col == "Detalles")
                {
                    string tktId = dgvHistorial.Rows[e.RowIndex].Cells["Ticket"].Value?.ToString() ?? "";
                    var t = DatosMemoria.Tickets.FirstOrDefault(x => x.Ticket == tktId);
                    if (t == null) return;
                    string items = string.Join("\n", t.Detalles.Select(d => $" - {d.Cantidad}x {d.Nombre} ({d.Talla})  ${d.Subtotal:N2}"));
                    MessageBox.Show(
                        $"TIENDA DE ROPA - TRENDSTOCK\nTicket: {t.Ticket}\nFecha: {t.Fecha:dd/MM/yyyy - HH:mm}\nEmpleado: {t.Empleado}\nMétodo: {t.MetodoPago}\n-----------------------------\n{items}\n-----------------------------\nTOTAL: ${t.Total:N2}",
                        col == "Imprimir" ? $"Imprimiendo {t.Ticket}" : $"Detalles de {t.Ticket}"
                    );
                }
            };

            CargarTablaHistorial();
            cont.Controls.AddRange(new Control[] { barraFiltro, dgvHistorial });
            pnlContenido.Controls.Add(cont);
        }

        private void CargarTablaHistorial()
        {
            dgvHistorial.Rows.Clear();
            var filtrados = DatosMemoria.Tickets.Where(t => t.Fecha.Date >= dtpDesde.Value.Date && t.Fecha.Date <= dtpHasta.Value.Date);
            foreach (var t in filtrados)
            {
                dgvHistorial.Rows.Add(t.Ticket, t.Fecha.ToString("dd/MM/yyyy - HH:mm"), t.Empleado, t.MetodoPago, $"${t.Total:N2}");
            }
        }
    }
}