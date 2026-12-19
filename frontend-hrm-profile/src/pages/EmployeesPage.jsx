import { useCallback, useEffect, useState } from 'react';
import {
  Card,
  Table,
  Button,
  Input,
  Select,
  Space,
  Modal,
  Form,
  DatePicker,
  Tag,
  Popconfirm,
  Typography,
  message,
} from 'antd';
import {
  PlusOutlined,
  EyeOutlined,
  EditOutlined,
  DeleteOutlined,
  SearchOutlined,
  DownloadOutlined,
  UploadOutlined,
} from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import dayjs from 'dayjs';
import axiosClient from '../api/axiosClient';
import { useAuth } from '../context/AuthContext';
import { getVietnameseErrorMessage } from '../utils/errorHelper';

const { Title } = Typography;

export default function EmployeesPage() {
  const { canEdit } = useAuth();
  const navigate = useNavigate();
  const [exporting, setExporting] = useState(false);
  const [importOpen, setImportOpen] = useState(false);
  const [importFile, setImportFile] = useState(null);
  const [importing, setImporting] = useState(false);
  const [importResult, setImportResult] = useState(null);

  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(false);
  const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });

  // Filters
  const [keyword, setKeyword] = useState('');
  const [unitID, setUnitID] = useState(undefined);
  const [positionID, setPositionID] = useState(undefined);
  const [degreeID, setDegreeID] = useState(undefined);

  // Catalog options
  const [units, setUnits] = useState([]);
  const [positions, setPositions] = useState([]);
  const [degrees, setDegrees] = useState([]);

  // Modal state
  const [modalOpen, setModalOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [editingEmployee, setEditingEmployee] = useState(null);
  const [form] = Form.useForm();

  useEffect(() => {
    const loadCatalogs = async () => {
      try {
        const [unitRes, posRes, degRes] = await Promise.all([
          axiosClient.get('/hrm/CatalogUnit', { params: { pageSize: 100 } }),
          axiosClient.get('/hrm/CatalogPosition', { params: { pageSize: 100 } }),
          axiosClient.get('/hrm/CatalogDegree', { params: { pageSize: 100 } }),
        ]);
        setUnits(unitRes.items || []);
        setPositions(posRes.items || []);
        setDegrees(degRes.items || []);
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải danh mục lọc.'));
      }
    };
    loadCatalogs();
  }, []);

  const fetchEmployees = useCallback(
    async (page = 1, pageSize = 10) => {
      setLoading(true);
      try {
        const res = await axiosClient.get('/hrm/HrEmployees', {
          params: {
            keyword: keyword || undefined,
            unitID,
            positionID,
            degreeID,
            page,
            pageSize,
          },
        });
        setEmployees(res.items || []);
        setPagination({ current: res.page, pageSize: res.pageSize, total: res.totalCount });
      } catch (error) {
        message.error(getVietnameseErrorMessage(error, 'Không thể tải danh sách nhân viên.'));
      } finally {
        setLoading(false);
      }
    },
    [keyword, unitID, positionID, degreeID]
  );

  useEffect(() => {
    fetchEmployees(1, 10);
  }, [fetchEmployees]);

  const openCreateModal = () => {
    setEditingEmployee(null);
    form.resetFields();
    form.setFieldsValue({ genderID: 1, isActived: true });
    setModalOpen(true);
  };

  const openEditModal = (record) => {
    setEditingEmployee(record);
    form.setFieldsValue({
      employeeCode: record.employeeCode,
      fullName: record.fullName,
      dateOfBirth: record.dateOfBirth ? dayjs(record.dateOfBirth) : null,
      genderID: record.genderID,
      degreeID: record.degreeID,
      unitID: record.unitID,
      positionID: record.positionID,
      phone: record.phone,
      email: record.email,
      isActived: record.isActived ?? true,
    });
    setModalOpen(true);
  };

  const handleSave = async () => {
    try {
      const values = await form.validateFields();
      setSaving(true);
      const payload = {
        ...values,
        dateOfBirth: values.dateOfBirth ? values.dateOfBirth.format('YYYY-MM-DD') : null,
      };

      if (editingEmployee) {
        await axiosClient.put(`/hrm/HrEmployees/${editingEmployee.employeeID}`, payload);
        message.success('Cập nhật hồ sơ nhân viên thành công!');
      } else {
        await axiosClient.post('/hrm/HrEmployees', payload);
        message.success('Thêm mới nhân viên thành công!');
      }

      setModalOpen(false);
      fetchEmployees(pagination.current, pagination.pageSize);
    } catch (error) {
      if (error?.errorFields) return;
      message.error(getVietnameseErrorMessage(error));
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id) => {
    try {
      await axiosClient.delete(`/hrm/HrEmployees/${id}`);
      message.success('Đã xóa mềm nhân viên!');
      fetchEmployees(pagination.current, pagination.pageSize);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error));
    }
  };

  const handleExport = async () => {
    setExporting(true);
    try {
      const blob = await axiosClient.get('/hrm/HrEmployees/export', {
        params: {
          keyword: keyword || undefined,
          unitID,
          positionID,
          degreeID,
        },
        responseType: 'blob',
      });
      const url = window.URL.createObjectURL(new Blob([blob]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `DanhSachNhanVien_${dayjs().format('YYYYMMDD_HHmmss')}.xlsx`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
      message.success('Đã xuất file Excel danh sách nhân viên!');
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Xuất Excel thất bại.'));
    } finally {
      setExporting(false);
    }
  };

  const handleImport = async () => {
    if (!importFile) {
      message.warning('Vui lòng chọn file Excel (.xlsx) để import!');
      return;
    }
    setImporting(true);
    try {
      const formData = new FormData();
      formData.append('file', importFile);
      const res = await axiosClient.post('/hrm/HrEmployees/import', formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
      setImportResult(res);
      message.success(`Import hoàn tất: thành công ${res.successCount ?? 0} dòng.`);
      fetchEmployees(1, pagination.pageSize);
    } catch (error) {
      message.error(getVietnameseErrorMessage(error, 'Import Excel thất bại.'));
    } finally {
      setImporting(false);
    }
  };

  const columns = [
    {
      title: 'Mã NV',
      dataIndex: 'employeeCode',
      width: 110,
      render: (val) => <Tag color="blue">{val}</Tag>,
    },
    {
      title: 'Họ và tên',
      dataIndex: 'fullName',
      render: (val) => <span className="font-medium text-slate-800">{val}</span>,
    },
    {
      title: 'Học vị',
      dataIndex: 'degreeName',
      render: (val) => val || '-',
    },
    {
      title: 'Đơn vị',
      dataIndex: 'unitName',
      render: (val) => val || '-',
    },
    {
      title: 'Chức vụ',
      dataIndex: 'positionName',
      render: (val) => val || '-',
    },
    {
      title: 'Thao tác',
      key: 'actions',
      width: canEdit ? 260 : 140,
      render: (_, record) => (
        <Space size="small">
          <Button
            type="primary"
            ghost
            size="small"
            icon={<EyeOutlined />}
            onClick={() => navigate(`/employees/${record.employeeID}`)}
          >
            Xem chi tiết
          </Button>
          {canEdit && (
            <>
              <Button size="small" icon={<EditOutlined />} onClick={() => openEditModal(record)}>
                Sửa
              </Button>
              <Popconfirm
                title="Xóa nhân viên?"
                description="Hồ sơ nhân viên sẽ được chuyển sang trạng thái ngừng hoạt động."
                okText="Xóa"
                cancelText="Hủy"
                onConfirm={() => handleDelete(record.employeeID)}
              >
                <Button size="small" danger icon={<DeleteOutlined />} />
              </Popconfirm>
            </>
          )}
        </Space>
      ),
    },
  ];

  return (
    <Card className="shadow-sm rounded-xl">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <Title level={4} className="!m-0">
          Danh sách Nhân viên
        </Title>
        {canEdit && (
          <Space>
            <Button icon={<DownloadOutlined />} loading={exporting} onClick={handleExport}>
              Xuất Excel
            </Button>
            <Button icon={<UploadOutlined />} onClick={() => { setImportOpen(true); setImportResult(null); setImportFile(null); }}>
              Import Excel
            </Button>
            <Button type="primary" icon={<PlusOutlined />} onClick={openCreateModal}>
              Thêm nhân viên
            </Button>
          </Space>
        )}
      </div>

      <div className="grid grid-cols-1 md:grid-cols-4 gap-3 mb-4">
        <Input
          allowClear
          prefix={<SearchOutlined className="text-slate-400" />}
          placeholder="Tìm mã NV, họ tên, email..."
          value={keyword}
          onChange={(e) => setKeyword(e.target.value)}
        />
        <Select
          allowClear
          placeholder="Lọc theo đơn vị"
          value={unitID}
          onChange={setUnitID}
          options={units.map((u) => ({ value: u.unitID, label: u.unitName }))}
        />
        <Select
          allowClear
          placeholder="Lọc theo chức vụ"
          value={positionID}
          onChange={setPositionID}
          options={positions.map((p) => ({ value: p.chucVuId, label: p.name }))}
        />
        <Select
          allowClear
          placeholder="Lọc theo học vị"
          value={degreeID}
          onChange={setDegreeID}
          options={degrees.map((d) => ({ value: d.hocViID, label: d.name }))}
        />
      </div>

      <Table
        rowKey="employeeID"
        loading={loading}
        columns={columns}
        dataSource={employees}
        pagination={{
          current: pagination.current,
          pageSize: pagination.pageSize,
          total: pagination.total,
          showSizeChanger: true,
          showTotal: (total) => `Tổng ${total} nhân viên`,
          onChange: (page, pageSize) => fetchEmployees(page, pageSize),
        }}
      />

      <Modal
        title={editingEmployee ? 'Cập nhật Hồ sơ Nhân viên' : 'Thêm mới Nhân viên'}
        open={modalOpen}
        onOk={handleSave}
        onCancel={() => setModalOpen(false)}
        confirmLoading={saving}
        width={680}
        okText="Lưu"
        cancelText="Hủy"
      >
        <Form form={form} layout="vertical" className="mt-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-4">
            <Form.Item
              label="Mã nhân viên"
              name="employeeCode"
              rules={[
                { required: true, message: 'Vui lòng nhập mã nhân viên!' },
                { max: 32, message: 'Mã nhân viên tối đa 32 ký tự!' },
              ]}
            >
              <Input placeholder="Ví dụ: NV009" />
            </Form.Item>

            <Form.Item
              label="Họ và tên"
              name="fullName"
              rules={[
                { required: true, message: 'Vui lòng nhập họ và tên!' },
                { max: 128, message: 'Họ tên tối đa 128 ký tự!' },
              ]}
            >
              <Input placeholder="Nhập họ và tên" />
            </Form.Item>

            <Form.Item label="Ngày sinh" name="dateOfBirth">
              <DatePicker className="w-full" format="DD/MM/YYYY" placeholder="Chọn ngày sinh" />
            </Form.Item>

            <Form.Item label="Giới tính" name="genderID">
              <Select
                options={[
                  { value: 1, label: 'Nam' },
                  { value: 2, label: 'Nữ' },
                ]}
              />
            </Form.Item>

            <Form.Item label="Học vị" name="degreeID">
              <Select
                allowClear
                placeholder="Chọn học vị"
                options={degrees.map((d) => ({ value: d.hocViID, label: d.name }))}
              />
            </Form.Item>

            <Form.Item label="Đơn vị công tác" name="unitID">
              <Select
                allowClear
                placeholder="Chọn đơn vị"
                options={units.map((u) => ({ value: u.unitID, label: u.unitName }))}
              />
            </Form.Item>

            <Form.Item label="Chức vụ" name="positionID">
              <Select
                allowClear
                placeholder="Chọn chức vụ"
                options={positions.map((p) => ({ value: p.chucVuId, label: p.name }))}
              />
            </Form.Item>

            <Form.Item
              label="Số điện thoại"
              name="phone"
              rules={[{ max: 20, message: 'Số điện thoại tối đa 20 ký tự!' }]}
            >
              <Input placeholder="Ví dụ: 0912345678" />
            </Form.Item>

            <Form.Item
              label="Email"
              name="email"
              className="sm:col-span-2"
              rules={[
                { type: 'email', message: 'Email không đúng định dạng!' },
                { max: 128, message: 'Email tối đa 128 ký tự!' },
              ]}
            >
              <Input placeholder="example@hrm.edu.vn" />
            </Form.Item>
          </div>
        </Form>
      </Modal>

      {/* Modal Import Excel */}
      <Modal
        title="Import nhân viên từ Excel"
        open={importOpen}
        onCancel={() => setImportOpen(false)}
        footer={
          importResult
            ? [
                <Button key="close" type="primary" onClick={() => setImportOpen(false)}>
                  Đóng
                </Button>,
              ]
            : [
                <Button key="cancel" onClick={() => setImportOpen(false)}>
                  Hủy
                </Button>,
                <Button key="ok" type="primary" loading={importing} onClick={handleImport}>
                  Import
                </Button>,
              ]
        }
        width={640}
      >
        <div className="space-y-4 mt-2">
          <div className="text-sm text-slate-600 bg-blue-50 p-3 rounded">
            Cấu trúc cột file Excel (dòng 1 là tiêu đề):
            <b> Mã NV | Họ tên | Ngày sinh (dd/MM/yyyy) | Giới tính | Học vị | Đơn vị | Chức vụ | SĐT | Email</b>
            <br />
            Học vị / Đơn vị / Chức vụ phải trùng tên trong Danh mục của hệ thống.
          </div>
          <input
            type="file"
            accept=".xlsx"
            onChange={(e) => setImportFile(e.target.files?.[0] ?? null)}
            className="block w-full text-sm border border-slate-300 rounded p-2"
          />
          {importResult && (
            <div className="space-y-2">
              <div className="text-sm">
                <Tag color="green">Thành công: {importResult.successCount}</Tag>
                <Tag color={importResult.errorCount > 0 ? 'red' : 'default'}>
                  Lỗi: {importResult.errorCount}
                </Tag>
              </div>
              {importResult.errors?.length > 0 && (
                <Table
                  size="small"
                  rowKey={(r) => `${r.row}-${r.message}`}
                  dataSource={importResult.errors}
                  pagination={{ pageSize: 5 }}
                  columns={[
                    { title: 'Dòng', dataIndex: 'row', width: 60 },
                    { title: 'Mã NV', dataIndex: 'employeeCode', width: 100 },
                    { title: 'Lỗi', dataIndex: 'message' },
                  ]}
                />
              )}
            </div>
          )}
        </div>
      </Modal>
    </Card>
  );
}
