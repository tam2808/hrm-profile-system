const MSG_CODE_MAP = {
  ERR_AUTH_INVALID: 'Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.',
  ERR_AUTH_INVALID_CREDENTIALS: 'Tên đăng nhập hoặc mật khẩu không chính xác.',
  ERR_AUTH_TOKEN_INVALID: 'Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.',
  ERR_AUTH_REFRESH_TOKEN_INVALID: 'Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại.',
  ERR_VALIDATION_INVALID: 'Dữ liệu đầu vào không hợp lệ. Vui lòng kiểm tra lại.',
  ERR_CONFLICT: 'Dữ liệu bị trùng lặp hoặc đang được sử dụng.',
  ERR_UNIT_GROUP_NAME_INVALID: 'Tên nhóm đơn vị không hợp lệ (tối đa 100 ký tự).',
  ERR_UNIT_GROUP_ID_NOT_FOUND: 'Không tìm thấy nhóm đơn vị.',
  ERR_UNIT_NAME_INVALID: 'Tên đơn vị không hợp lệ (tối đa 128 ký tự).',
  ERR_UNIT_ID_NOT_FOUND: 'Không tìm thấy đơn vị.',
  ERR_DEGREE_NAME_INVALID: 'Tên học vị không hợp lệ (tối đa 100 ký tự).',
  ERR_DEGREE_ID_NOT_FOUND: 'Không tìm thấy học vị.',
  ERR_POSITION_NAME_INVALID: 'Tên chức vụ không hợp lệ (tối đa 128 ký tự).',
  ERR_POSITION_ID_NOT_FOUND: 'Không tìm thấy chức vụ.',
  ERR_EMPLOYEE_CODE_INVALID: 'Mã nhân viên không hợp lệ (tối đa 32 ký tự).',
  ERR_EMPLOYEE_NAME_INVALID: 'Họ tên nhân viên không hợp lệ (tối đa 128 ký tự).',
  ERR_EMPLOYEE_EMAIL_INVALID: 'Email không đúng định dạng.',
  ERR_EMPLOYEE_ID_NOT_FOUND: 'Không tìm thấy hồ sơ nhân viên.',
  ERR_WORK_HISTORY_UNIT_INVALID: 'Đơn vị công tác không hợp lệ (tối đa 256 ký tự).',
  ERR_WORK_HISTORY_DATE_INVALID: 'Ngày kết thúc phải lớn hơn ngày bắt đầu.',
  ERR_WORK_HISTORY_ID_NOT_FOUND: 'Không tìm thấy quá trình công tác.',
  ERR_EMPLOYMENT_CONCURRENT_INVALID: 'Chức vụ kiêm nhiệm không được trùng với chức vụ chính.',
  ERR_EMPLOYMENT_ID_NOT_FOUND: 'Không tìm thấy thông tin bổ nhiệm.',
  ERR_INTERNAL_SERVER: 'Lỗi hệ thống máy chủ. Vui lòng thử lại sau.',
};

export function getVietnameseErrorMessage(error, fallback = 'Thao tác thất bại. Vui lòng thử lại.') {
  const data = error?.response?.data;
  if (data) {
    if (data.message && typeof data.message === 'string') {
      return data.msgCode ? `${data.message} (${data.msgCode})` : data.message;
    }
    if (data.msgCode && MSG_CODE_MAP[data.msgCode]) {
      return `${MSG_CODE_MAP[data.msgCode]} (${data.msgCode})`;
    }
  }
  if (error?.response?.status === 403) {
    return 'Bạn không có quyền thực hiện chức năng này.';
  }
  return error?.message || fallback;
}
