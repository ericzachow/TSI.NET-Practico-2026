import { useState, useEffect } from 'react';
import { paisService, confederacionService } from '../services/api';

function PaisSearch() {
  const [paises, setPaises] = useState([]);
  const [confederaciones, setConfederaciones] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // Cargar datos al iniciar
  useEffect(() => {
    loadPaises();
    loadConfederaciones();
  }, []);

  const loadPaises = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await paisService.getAll();
      setPaises(response.data);
    } catch (err) {
      setError('Error al cargar los países. Verifica que la API esté corriendo.');
      console.error('Error:', err);
    } finally {
      setLoading(false);
    }
  };

  const loadConfederaciones = async () => {
    try {
      const response = await confederacionService.getAll();
      setConfederaciones(response.data);
    } catch (err) {
      console.error('Error cargando confederaciones:', err);
    }
  };

  // Búsqueda full-text
  const handleSearch = async (e) => {
    e.preventDefault();
    console.log('🔍 handleSearch llamado con:', searchTerm);
    if (!searchTerm.trim()) {
      loadPaises();
      return;
    }

    try {
      setLoading(true);
      setError(null);
      // Log de la URL que se va a llamar
      const url = `/PaisesApi/buscar?nombre=${encodeURIComponent(searchTerm)}`;
      console.log('🌐 Llamando a:', url);
      const response = await paisService.search(searchTerm);
      console.log('✅ Respuesta de la API:', response.data);
      console.log('📊 Cantidad de resultados:', response.data.length);
      setPaises(response.data);
    } catch (err) {
      console.error('❌ Error en búsqueda:', err.message);
      console.error('❌ Detalles:', err);
      setError('Error en la búsqueda');
      //console.error('Error:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleClear = () => {
    setSearchTerm('');
    loadPaises();
  };

  // Obtener nombre de confederación por ID
  const getConfederacionNombre = (confederacionId) => {
    const conf = confederaciones.find(c => c.id === confederacionId);
    return conf ? conf.nombre : 'N/A';
  };

  return (
    <div className="container mt-4">
      <div className="row mb-4">
        <div className="col-12">
          <h1 className="text-center">
            <i className="bi bi-globe"></i> 🌍 Búsqueda de Países
          </h1>
          <p className="text-center text-muted">
            Componente cargado correctamente ✅
          </p>
        </div>
      </div>

      {/* Formulario de búsqueda */}
      <div className="row mb-4">
        <div className="col-md-8 mx-auto">
          <form onSubmit={handleSearch} className="card p-3 shadow-sm">
            <div className="row g-2">
              <div className="col-md-8">
                <input
                  type="text"
                  className="form-control form-control-lg"
                  placeholder="Buscar país por nombre..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                />
              </div>
              <div className="col-md-2">
                <button 
                  type="submit" 
                  className="btn btn-primary w-100"
                  disabled={loading}
                >
                  {loading ? '🔍 Buscando...' : '🔍 Buscar'}
                </button>
              </div>
              <div className="col-md-2">
                <button 
                  type="button" 
                  className="btn btn-secondary w-100"
                  onClick={handleClear}
                  disabled={loading}
                >
                  ♻️ Limpiar
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>

      {/* Mensaje de error */}
      {error && (
        <div className="alert alert-danger alert-dismissible fade show" role="alert">
          {error}
          <button type="button" className="btn-close" onClick={() => setError(null)}></button>
        </div>
      )}

      {/* Loading spinner */}
      {loading && (
        <div className="text-center my-4">
          <div className="spinner-border text-primary" role="status">
            <span className="visually-hidden">Cargando...</span>
          </div>
        </div>
      )}

      {/* Tabla de resultados - Responsive */}
      {!loading && (
        <div className="row">
          <div className="col-12">
            <div className="card shadow-sm">
              <div className="card-header bg-primary text-white">
                <h5 className="mb-0">📋 Resultados ({paises.length} países)</h5>
              </div>
              <div className="card-body">
                <div className="table-responsive">
                  <table className="table table-striped table-hover">
                    <thead className="table-dark">
                      <tr>
                        <th>ID</th>
                        <th>🏳️ País</th>
                        <th>🏆 Confederación</th>
                        <th>📅 Fecha de Afiliación</th>
                      </tr>
                    </thead>
                    <tbody>
                      {paises.length === 0 ? (
                        <tr>
                          <td colSpan="4" className="text-center text-muted py-4">
                            No se encontraron países
                          </td>
                        </tr>
                      ) : (
                        paises.map((pais) => (
                          <tr key={pais.id}>
                            <td>{pais.id}</td>
                            <td><strong>{pais.nombre}</strong></td>
                            <td>
                              <span className="badge bg-info text-dark">
                                {getConfederacionNombre(pais.confederacionId)}
                              </span>
                            </td>
                            <td>
                              {new Date(pais.fechaAfiliacion).toLocaleDateString('es-ES', {
                                year: 'numeric',
                                month: 'long',
                                day: 'numeric'
                              })}
                            </td>
                          </tr>
                        ))
                      )}
                    </tbody>
                  </table>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default PaisSearch;