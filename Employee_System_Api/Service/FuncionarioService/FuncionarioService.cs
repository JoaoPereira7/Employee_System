using Employee_System_Api.DataContext;
using Employee_System_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_System_Api.Service.FuncionarioService
{
    public class FuncionarioService : IFuncionarioInterface
    {
        private readonly ApplicationDbContext _dbContext;

        public FuncionarioService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ServiceResponse<List<FuncionarioModel>>> CreateFuncionarios(FuncionarioModel novoFuncionarioModel)
        {
            ServiceResponse<List<FuncionarioModel>> serviceResponse = new ServiceResponse<List<FuncionarioModel>>();

            try
            {
                if (novoFuncionarioModel == null)
                {
                    serviceResponse.Dados = null;
                    serviceResponse.Message = "Dados inválidos";
                    serviceResponse.Success = false;

                    return serviceResponse;
                }

                _dbContext.Funcionarios.Add(novoFuncionarioModel);
                await _dbContext.SaveChangesAsync();

                serviceResponse.Dados = _dbContext.Funcionarios.ToList();
                serviceResponse.Message = "Funcionario cadastrado com sucesso";
                serviceResponse.Success = true;


            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<List<FuncionarioModel>>> DeleteFuncionario(int id)
        {
            ServiceResponse<List<FuncionarioModel>> serviceResponse = new ServiceResponse<List<FuncionarioModel>>();

            try
            {
                if (id != null)
                {
                    FuncionarioModel funcionario = _dbContext.Funcionarios.AsNoTracking().FirstOrDefault(f => f.FuncionarioId == id);

                    if (funcionario == null)
                    {
                        serviceResponse.Dados = null;
                        serviceResponse.Message = "Funcionario não localizado";
                        serviceResponse.Success = false;

                        return serviceResponse;
                    }

                    _dbContext.Funcionarios.Remove(funcionario);
                    await _dbContext.SaveChangesAsync();

                    serviceResponse.Message = "Funcionario removido com sucesso";
                    serviceResponse.Success = true;
                    serviceResponse.Dados = _dbContext.Funcionarios.ToList();
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<FuncionarioModel>> GetFuncionarioById(int id)
        {
            ServiceResponse<FuncionarioModel> serviceResponse = new ServiceResponse<FuncionarioModel>();

            try
            {
                if (id != null)
                {
                    FuncionarioModel funcionario = _dbContext.Funcionarios.FirstOrDefault(f => f.FuncionarioId == id);

                    if (funcionario == null)
                    {
                        serviceResponse.Dados = null;
                        serviceResponse.Message = "Funcionario não localizado";
                        serviceResponse.Success = false;

                        return serviceResponse;
                    }

                    serviceResponse.Dados = funcionario;
                    serviceResponse.Message = "Funcionario encontrado com sucesso";
                    serviceResponse.Success = true;
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<List<FuncionarioModel>>> GetFuncionarios()
        {
            ServiceResponse<List<FuncionarioModel>> serviceResponse = new ServiceResponse<List<FuncionarioModel>>();

            try
            {
                serviceResponse.Dados = _dbContext.Funcionarios.ToList();
                serviceResponse.Message = serviceResponse.Dados.Count == 0 ? "Nenhum dado encontrado" : "Funcionarios retornados com sucesso";
                serviceResponse.Success = true;

            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<List<FuncionarioModel>>> InativaFuncionario(int id)
        {
            ServiceResponse<List<FuncionarioModel>> serviceResponse = new ServiceResponse<List<FuncionarioModel>>();

            try
            {
                if (id != null)
                {
                    FuncionarioModel funcionario = _dbContext.Funcionarios.FirstOrDefault(f => f.FuncionarioId == id);

                    if (funcionario == null)
                    {
                        serviceResponse.Dados = null;
                        serviceResponse.Message = "Funcionario não localizado";
                        serviceResponse.Success = false;

                        return serviceResponse;
                    }

                    funcionario.Ativo = false;
                    funcionario.DataDeAlteracao = DateTime.Now.ToLocalTime();

                    _dbContext.Funcionarios.Update(funcionario);
                    await _dbContext.SaveChangesAsync();  
                    
                    serviceResponse.Message = "Funcionario inativo com sucesso";
                    serviceResponse.Success = true;
                    serviceResponse.Dados = _dbContext.Funcionarios.ToList();
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }

        public async Task<ServiceResponse<List<FuncionarioModel>>> UpdateFuncionarios(FuncionarioModel editadoFuncionarioModel)
        {
            ServiceResponse<List<FuncionarioModel>> serviceResponse = new ServiceResponse<List<FuncionarioModel>>();

            try
            {
                if (editadoFuncionarioModel != null)
                {
                    FuncionarioModel funcionario = _dbContext.Funcionarios.AsNoTracking().FirstOrDefault(f => f.FuncionarioId == editadoFuncionarioModel.FuncionarioId);
                    
                    if (funcionario == null)
                    {
                        serviceResponse.Dados = null;
                        serviceResponse.Message = "Funcionario não localizado";
                        serviceResponse.Success = false;

                        return serviceResponse;
                    }

                    funcionario.DataDeAlteracao = DateTime.Now.ToLocalTime();

                    _dbContext.Funcionarios.Update(editadoFuncionarioModel);
                    await _dbContext.SaveChangesAsync();

                    serviceResponse.Message = "Funcionario editado com sucesso";
                    serviceResponse.Success = true;
                    serviceResponse.Dados = _dbContext.Funcionarios.ToList();
                }
            }
            catch (Exception ex)
            {
                serviceResponse.Message = ex.Message;
                serviceResponse.Success = false;
            }

            return serviceResponse;
        }
    }
}
